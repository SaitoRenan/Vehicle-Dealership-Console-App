using Concessionaria.Banco;
using Concessionaria.Models;
using Dapper;

namespace Concessionaria.Repositories;

public class CarroRepository(BancoDeDados banco)
{
    // LEFT JOIN: traz o carro mesmo que ele não tenha venda nem reserva.
    private const string Consulta = """
        SELECT c.*, r.nome AS reserva_cliente,
               CASE WHEN v.id IS NOT NULL THEN 'Vendido' WHEN c.reserva_cliente_id IS NOT NULL THEN 'Reservado' ELSE 'Disponível' END AS situacao
        FROM carros c
        LEFT JOIN vendas v ON v.carro_id = c.id
        LEFT JOIN clientes r ON r.id = c.reserva_cliente_id
        """;

    public async Task<IEnumerable<Carro>> ListarAsync(string? busca = null, string? situacao = null)
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Carro>($"""
            SELECT * FROM ({Consulta}) t
            WHERE (@busca IS NULL OR CONCAT(marca, ' ', modelo, ' ', placa) LIKE CONCAT('%', @busca, '%'))
              AND (@situacao IS NULL OR situacao = @situacao)
            ORDER BY situacao = 'Vendido', preco
            """, new { busca = string.IsNullOrWhiteSpace(busca) ? null : busca.Trim(), situacao = string.IsNullOrWhiteSpace(situacao) ? null : situacao });
    }

    public async Task<int> CriarAsync(CarroPedido c)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("""
            INSERT INTO carros (marca, modelo, ano, cor, placa, km, preco) VALUES (@Marca, @Modelo, @Ano, @Cor, @Placa, @Km, @Preco);
            SELECT LAST_INSERT_ID();
            """, Arrumar(c));
    }

    public async Task<bool> AlterarAsync(int id, CarroPedido c)
    {
        await using var con = await banco.AbrirAsync();
        var p = new DynamicParameters(Arrumar(c));
        p.Add("id", id);
        return await con.ExecuteAsync("UPDATE carros SET marca = @Marca, modelo = @Modelo, ano = @Ano, cor = @Cor, placa = @Placa, km = @Km, preco = @Preco WHERE id = @id", p) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM carros WHERE id = @id", new { id }) > 0;
    }

    /// <summary>clienteId nulo desfaz a reserva.</summary>
    public async Task ReservarAsync(int id, int? clienteId)
    {
        await using var con = await banco.AbrirAsync();
        await con.ExecuteAsync("UPDATE carros SET reserva_cliente_id = @clienteId WHERE id = @id", new { id, clienteId });
    }

    // "abc-1d23" e "ABC1D23" são a mesma placa.
    private static CarroPedido Arrumar(CarroPedido c) => c with { Placa = c.Placa.Replace("-", "").ToUpperInvariant() };
}
