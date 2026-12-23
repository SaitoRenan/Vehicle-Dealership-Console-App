using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Concessionaria.Testes;

/// <summary>
/// Liga o programa inteiro, com um banco de verdade que só existe durante o teste.
/// Precisa da variável TESTE_BANCO, por exemplo: Server=localhost;User=root;Password=
/// </summary>
public abstract class ProgramaDeTeste : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _programa;
    protected readonly HttpClient Visitante, Admin;

    protected ProgramaDeTeste(bool exemplo = false)
    {
        var servidor = Environment.GetEnvironmentVariable("TESTE_BANCO") ?? "Server=localhost;User=root;Password=";
        _programa = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("ConnectionStrings:Banco", $"{servidor.TrimEnd(';')};Database=teste_{Guid.NewGuid():N}");
            b.UseSetting("Admin:Senha", "senha-do-teste");
            b.UseSetting("DadosDeExemplo", exemplo ? "true" : "false");
        });
        Visitante = _programa.CreateClient();
        Admin = _programa.CreateClient();
    }

    public async Task InitializeAsync() =>
        (await Admin.PostAsJsonAsync("/api/entrar", new { usuario = "admin", senha = "senha-do-teste" })).EnsureSuccessStatusCode();

    public async Task DisposeAsync()
    {
        var banco = (Banco.BancoDeDados)_programa.Services.GetService(typeof(Banco.BancoDeDados))!;
        await using (var con = await banco.AbrirAsync())
        {
            var comando = con.CreateCommand();
            comando.CommandText = $"DROP DATABASE `{con.Database}`";
            await comando.ExecuteNonQueryAsync();
        }
        await _programa.DisposeAsync();
    }

    protected async Task<JsonElement> Ler(string caminho) => await Admin.GetFromJsonAsync<JsonElement>("/api/" + caminho);

    protected async Task<int> Criar(string caminho, object dados)
    {
        var r = await Admin.PostAsJsonAsync("/api/" + caminho, dados);
        Assert.True(r.StatusCode == HttpStatusCode.Created, await r.Content.ReadAsStringAsync());
        return (await r.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }

    /// <summary>Espera uma recusa e devolve o texto dela.</summary>
    protected async Task<string> Recusa(string caminho, object dados, HttpStatusCode esperado = HttpStatusCode.Conflict)
    {
        var r = await Admin.PostAsJsonAsync("/api/" + caminho, dados);
        Assert.Equal(esperado, r.StatusCode);
        return (await r.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("erro").GetString()!;
    }
}
