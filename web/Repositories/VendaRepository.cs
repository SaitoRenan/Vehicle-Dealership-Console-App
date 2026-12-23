using Concessionaria.Banco;
using Concessionaria.Models;
using Dapper;

namespace Concessionaria.Repositories;

public class VendaRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Venda>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Venda>("""
            SELECT v.*, CONCAT(c.marca, ' ', c.modelo, ' ', c.ano) AS carro, c.placa, p.nome AS cliente
            FROM vendas v
            JOIN carros c ON c.id = v.carro_id
            JOIN clientes p ON p.id = v.cliente_id
            ORDER BY v.data DESC, v.id DESC
            """);
    }

    /// <summary>Cancelar é apagar a venda. O carro volta sozinho para o estoque.</summary>
    public async Task<bool> CancelarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM vendas WHERE id = @id", new { id }) > 0;
    }

    public async Task<object> PainelAsync()
    {
        await using var con = await banco.AbrirAsync();
        var estoque = await con.QuerySingleAsync("SELECT COUNT(*) AS carros, COALESCE(SUM(preco), 0) AS valor FROM carros WHERE id NOT IN (SELECT carro_id FROM vendas)");
        var vendas = await con.QuerySingleAsync("SELECT COUNT(*) AS quantidade, COALESCE(SUM(preco), 0) AS total, COALESCE(AVG(preco), 0) AS media FROM vendas");
        var meses = await con.QueryAsync("""
            SELECT DATE_FORMAT(data, '%Y-%m') AS mes, COUNT(*) AS quantidade, SUM(preco) AS total
            FROM vendas WHERE data >= DATE_SUB(CURDATE(), INTERVAL 6 MONTH) GROUP BY DATE_FORMAT(data, '%Y-%m') ORDER BY mes
            """);
        var marcas = await con.QueryAsync("""
            SELECT c.marca, COUNT(*) AS carros, SUM(c.preco) AS valor
            FROM carros c WHERE c.id NOT IN (SELECT carro_id FROM vendas) GROUP BY c.marca ORDER BY valor DESC
            """);
        return new { estoque, vendas, meses, marcas };
    }
}
