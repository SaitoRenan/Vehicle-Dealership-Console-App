using Dapper;
using Concessionaria.Services;
using MySqlConnector;

namespace Concessionaria.Banco;

/// <summary>Prepara o banco quando o programa liga: cria o que falta e nunca apaga nada.</summary>
public class BancoInicial(BancoDeDados banco, UsuarioService usuarios, IConfiguration config, ILogger<BancoInicial> log)
{
    public async Task PrepararAsync()
    {
        await CriarBancoAsync();
        await using var con = await banco.AbrirAsync();
        await con.ExecuteAsync(LerSql("01-tabelas.sql"));

        if (config.GetValue("DadosDeExemplo", true) && await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM carros") == 0)
        {
            await con.ExecuteAsync(LerSql("02-dados.sql"));
            log.LogInformation("Banco criado com os dados de exemplo.");
        }

        var senha = config["Admin:Senha"];
        if (!string.IsNullOrWhiteSpace(senha)) await usuarios.GarantirAdminAsync(config["Admin:Usuario"] ?? "admin", senha);
        else log.LogWarning("Admin:Senha não foi definida. O site abre, mas ninguém consegue entrar para editar.");
    }

    private async Task CriarBancoAsync()
    {
        var c = new MySqlConnectionStringBuilder(banco.Conexao);
        var nome = c.Database;
        c.Database = "";
        await using var con = new MySqlConnection(c.ConnectionString);
        await con.OpenAsync();
        await con.ExecuteAsync($"CREATE DATABASE IF NOT EXISTS `{nome.Replace("`", "")}` CHARACTER SET utf8mb4");
    }

    // Os arquivos .sql vão junto dentro do programa (EmbeddedResource no .csproj).
    private static string LerSql(string arquivo)
    {
        var tipo = typeof(BancoInicial);
        using var fluxo = tipo.Assembly.GetManifestResourceStream($"{tipo.Namespace}.{arquivo}")!;
        return new StreamReader(fluxo).ReadToEnd();
    }
}
