using Concessionaria.Banco;
using Concessionaria.Models;
using Dapper;

namespace Concessionaria.Repositories;

public class ClienteRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Cliente>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Cliente>("SELECT c.*, (SELECT COUNT(*) FROM vendas v WHERE v.cliente_id = c.id) AS compras FROM clientes c ORDER BY c.nome");
    }

    public async Task<int> CriarAsync(ClientePedido c)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("""
            INSERT INTO clientes (nome, cpf, nascimento, telefone, email, cidade) VALUES (@Nome, @Cpf, @Nascimento, @Telefone, @Email, @Cidade);
            SELECT LAST_INSERT_ID();
            """, c with { Cpf = CpfAttribute.SoNumeros(c.Cpf) });
    }

    public async Task<bool> AlterarAsync(int id, ClientePedido c)
    {
        await using var con = await banco.AbrirAsync();
        var p = new DynamicParameters(c with { Cpf = CpfAttribute.SoNumeros(c.Cpf) });
        p.Add("id", id);
        return await con.ExecuteAsync("UPDATE clientes SET nome = @Nome, cpf = @Cpf, nascimento = @Nascimento, telefone = @Telefone, email = @Email, cidade = @Cidade WHERE id = @id", p) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM clientes WHERE id = @id", new { id }) > 0;
    }
}
