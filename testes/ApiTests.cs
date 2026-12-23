using System.Net;
using System.Net.Http.Json;

namespace Concessionaria.Testes;

public class ApiTests : ProgramaDeTeste
{
    private static object Carro(string placa = "ABC1D23", decimal preco = 50_000, int ano = 2020) => new { marca = "Fiat", modelo = "Argo", ano, cor = "Prata", placa, km = 10_000, preco };
    private static object Cliente(string cpf = "529.982.247-25", string nascimento = "1990-01-01", string nome = "Ana Souza") => new { nome, cpf, nascimento, telefone = "(69) 90000-0000", email = "ana@exemplo.com", cidade = "Ji-Paraná" };
    private static object Venda(int carroId, int clienteId) => new { carroId, clienteId, preco = 50_000, entrada = 50_000, parcelas = 0, jurosMes = 0 };

    private async Task<string> Situacao(int carro) => (await Ler("carros")).EnumerateArray().Single(c => c.GetProperty("id").GetInt32() == carro).GetProperty("situacao").GetString()!;

    [Fact]
    public async Task Venda_do_comeco_ao_fim()
    {
        var carro = await Criar("carros", Carro());
        var cliente = await Criar("clientes", Cliente());
        Assert.Equal("Disponível", await Situacao(carro));

        var venda = await Criar("vendas", new { carroId = carro, clienteId = cliente, preco = 48_000, entrada = 8_000, parcelas = 48, jurosMes = 1.89 });
        Assert.Equal("Vendido", await Situacao(carro));
        var salva = (await Ler("vendas")).EnumerateArray().Single();
        var conta = await Ler("simulacao?preco=48000&entrada=8000&parcelas=48&juros=1.89");
        Assert.Equal(conta.GetProperty("valorParcela").GetDecimal(), salva.GetProperty("valorParcela").GetDecimal());
        Assert.Equal(48_000, (await Ler("painel")).GetProperty("vendas").GetProperty("total").GetDecimal());

        Assert.Contains("já foi vendido", await Recusa("vendas", Venda(carro, cliente)));
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.DeleteAsync($"/api/carros/{carro}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.DeleteAsync($"/api/clientes/{cliente}")).StatusCode);

        // Cancelou: o carro volta para o pátio.
        (await Admin.DeleteAsync($"/api/vendas/{venda}")).EnsureSuccessStatusCode();
        Assert.Equal("Disponível", await Situacao(carro));
    }

    [Fact]
    public async Task Dois_vendedores_ao_mesmo_tempo_so_um_vende()
    {
        var carro = await Criar("carros", Carro());
        var cliente = await Criar("clientes", Cliente());
        var respostas = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Admin.PostAsJsonAsync("/api/vendas", Venda(carro, cliente))));
        Assert.Single(respostas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(7, respostas.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Carro_reservado_so_vai_para_quem_reservou()
    {
        var carro = await Criar("carros", Carro());
        var ana = await Criar("clientes", Cliente());
        var beto = await Criar("clientes", Cliente("111.444.777-35", nome: "Beto Lima"));
        (await Admin.PutAsJsonAsync($"/api/carros/{carro}/reserva", new { clienteId = ana })).EnsureSuccessStatusCode();

        Assert.Equal("Reservado", await Situacao(carro));
        Assert.Contains("reservado para outro", await Recusa("vendas", Venda(carro, beto)));
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.PutAsJsonAsync($"/api/carros/{carro}/reserva", new { clienteId = beto })).StatusCode);
        Assert.DoesNotContain("Ana Souza", await Visitante.GetStringAsync("/api/carros")); // o visitante não vê o nome

        await Criar("vendas", Venda(carro, ana));
        Assert.Equal("Vendido", await Situacao(carro));
    }

    [Fact]
    public async Task Cadastros_conferem_os_dados()
    {
        await Criar("carros", Carro());
        Assert.Contains("Já existe", await Recusa("carros", Carro("abc-1d23"))); // a mesma placa, escrita de outro jeito
        Assert.Contains("Placa", await Recusa("carros", Carro("KTG-12345"), HttpStatusCode.BadRequest));
        Assert.Contains("preço", await Recusa("carros", Carro("XYZ1234", 0), HttpStatusCode.BadRequest));
        Assert.Contains("futuro", await Recusa("carros", Carro("XYZ1234", ano: DateTime.Today.Year + 2), HttpStatusCode.BadRequest));
        Assert.Equal("Confira o CPF.", await Recusa("clientes", Cliente("123.456.789-00"), HttpStatusCode.BadRequest));
        Assert.Contains("18 anos", await Recusa("clientes", Cliente(nascimento: DateTime.Today.AddYears(-17).ToString("yyyy-MM-dd")), HttpStatusCode.BadRequest));

        // Texto com aspas e SQL é só texto.
        const string nome = "Robert'); DROP TABLE carros;--";
        await Criar("clientes", Cliente(nome: nome));
        Assert.Equal(nome, (await Ler("clientes"))[0].GetProperty("nome").GetString());
        Assert.Equal(1, (await Ler("carros")).GetArrayLength());
    }

    [Fact]
    public async Task Visitante_ve_o_estoque_e_mais_nada()
    {
        Assert.Equal(HttpStatusCode.OK, (await Visitante.GetAsync("/api/carros")).StatusCode);
        foreach (var privado in new[] { "clientes", "vendas", "painel" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await Visitante.GetAsync("/api/" + privado)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Visitante.PostAsJsonAsync("/api/carros", Carro())).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Visitante.PostAsJsonAsync("/api/entrar", new { usuario = "admin", senha = "errada" })).StatusCode);
    }
}

public class DadosDeExemploTests() : ProgramaDeTeste(exemplo: true)
{
    [Fact]
    public async Task Os_carros_da_versao_de_console_vieram_para_o_banco()
    {
        var carros = (await Ler("carros")).EnumerateArray().ToDictionary(c => c.GetProperty("modelo").GetString()!, c => c.GetProperty("preco").GetDecimal());
        Assert.Equal(12, carros.Count);
        Assert.Equal((20_762m, 10_762m, 30_762m, 80_762m, 110_762m), (carros["Monza"], carros["Uno"], carros["Celta"], carros["Kwid"], carros["Pâmela"]));
        Assert.Equal("Uno", (await Ler("carros?busca=lmp1&situacao=Disponível"))[0].GetProperty("modelo").GetString());
        Assert.Equal(4, (await Ler("painel")).GetProperty("vendas").GetProperty("quantidade").GetInt32());
        Assert.All((await Ler("clientes")).EnumerateArray(), c => Assert.True(Models.CpfAttribute.Certo(c.GetProperty("cpf").GetString())));
    }
}
