using Concessionaria.Models;
using Concessionaria.Services;

namespace Concessionaria.Testes;

/// <summary>Testes só da conta e do CPF. Não precisam de banco.</summary>
public class VendaServiceTests
{
    [Fact]
    public void Parcela_segue_a_tabela_price()
    {
        // Conferido à mão: 10.000 em 12 vezes a 2% ao mês dá 945,60.
        var r = VendaService.Simular(12_000, 2_000, 12, 2);
        Assert.Equal(10_000, r.Financiado);
        Assert.Equal(945.60m, r.ValorParcela);
        Assert.Equal(2_000 + 945.60m * 12, r.TotalPago);
        Assert.Equal(1_347.20m, r.TotalDeJuros);
    }

    [Fact]
    public void Sem_juros_so_divide() => Assert.Equal(new Financiamento(50_000, 5_000, 74_500, 0), VendaService.Simular(74_500, 24_500, 10, 0));

    [Fact]
    public void A_vista_nao_tem_parcela() => Assert.Equal(new Financiamento(0, 0, 30_762, 0), VendaService.Simular(30_762, 30_762, 0, 0));

    [Theory]
    [InlineData(10_000, 12_000, 12)] // entrada maior que o preço
    [InlineData(10_000, 5_000, 0)]   // à vista sem pagar tudo
    [InlineData(10_000, 10_000, 12)] // nada para financiar
    public void Recusa_contas_que_nao_fecham(int preco, int entrada, int parcelas) =>
        Assert.Throws<RegraException>(() => VendaService.Simular(preco, entrada, parcelas, 1.5m));

    [Theory]
    [InlineData("529.982.247-25", true)]
    [InlineData("11144477735", true)]
    [InlineData("529.982.247-26", false)]
    [InlineData("111.111.111-11", false)]
    [InlineData("123", false)]
    public void Confere_o_cpf(string cpf, bool certo) => Assert.Equal(certo, CpfAttribute.Certo(cpf));
}
