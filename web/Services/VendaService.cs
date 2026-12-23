using Concessionaria.Banco;
using Concessionaria.Models;
using Concessionaria.Repositories;
using Dapper;
using MySqlConnector;

namespace Concessionaria.Services;

/// <summary>As regras da loja: financiamento, reserva e venda.</summary>
public class VendaService(BancoDeDados banco, CarroRepository carros)
{
    /// <summary>
    /// Tabela Price: todas as parcelas têm o mesmo valor.
    /// parcela = financiado × i ÷ (1 − (1 + i)^−n), em que i são os juros do mês e n é o número de parcelas.
    /// </summary>
    public static Financiamento Simular(decimal preco, decimal entrada, int parcelas, decimal jurosMes)
    {
        if (entrada > preco) throw new RegraException("A entrada não pode ser maior que o preço.", 400);
        var financiado = preco - entrada;

        if (parcelas == 0)
            return financiado == 0 ? new Financiamento(0, 0, preco, 0) : throw new RegraException("À vista, a entrada precisa ser o preço inteiro.", 400);
        if (financiado == 0) throw new RegraException("Não sobrou nada para financiar. Venda à vista.", 400);

        var i = (double)jurosMes / 100;
        var parcela = i == 0
            ? financiado / parcelas
            : (decimal)((double)financiado * i / (1 - Math.Pow(1 + i, -parcelas)));
        parcela = Math.Round(parcela, 2, MidpointRounding.AwayFromZero);

        var total = entrada + parcela * parcelas;
        return new Financiamento(financiado, parcela, total, jurosMes == 0 ? 0 : total - preco);
    }

    public async Task<int> VenderAsync(VendaPedido v)
    {
        var conta = Simular(v.Preco, v.Entrada, v.Parcelas, v.JurosMes);

        // Transação: conferir o carro, gravar a venda e limpar a reserva acontecem juntos, ou nada acontece.
        await using var con = await banco.AbrirAsync();
        await using var t = await con.BeginTransactionAsync();

        // FOR UPDATE segura a linha do carro: se dois vendedores clicarem juntos, o segundo espera o primeiro terminar.
        var carro = await con.QuerySingleOrDefaultAsync<Carro>("SELECT * FROM carros WHERE id = @CarroId FOR UPDATE", v, t) ?? throw RegraException.NaoEncontrado("Carro");
        if (carro.ReservaClienteId is { } dono && dono != v.ClienteId) throw new RegraException("Este carro está reservado para outro cliente.");

        int id;
        try
        {
            id = await con.ExecuteScalarAsync<int>("""
                INSERT INTO vendas (carro_id, cliente_id, data, preco, entrada, parcelas, juros_mes, valor_parcela)
                VALUES (@CarroId, @ClienteId, @hoje, @Preco, @Entrada, @Parcelas, @juros, @parcela);
                SELECT LAST_INSERT_ID();
                """, new { v.CarroId, v.ClienteId, hoje = DateOnly.FromDateTime(DateTime.Today), v.Preco, v.Entrada, v.Parcelas, juros = v.Parcelas == 0 ? 0 : v.JurosMes, parcela = conta.ValorParcela }, t);
        }
        catch (MySqlException e) when (e.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            throw new RegraException("Este carro já foi vendido.");
        }
        await con.ExecuteAsync("UPDATE carros SET reserva_cliente_id = NULL WHERE id = @CarroId", v, t);
        await t.CommitAsync();
        return id;
    }

    public async Task ReservarAsync(int carroId, int? clienteId)
    {
        var carro = (await carros.ListarAsync()).FirstOrDefault(c => c.Id == carroId) ?? throw RegraException.NaoEncontrado("Carro");
        if (carro.Situacao == "Vendido") throw new RegraException("Este carro já foi vendido.");
        if (clienteId != null && carro.Situacao == "Reservado") throw new RegraException($"Este carro já está reservado para {carro.ReservaCliente}.");
        await carros.ReservarAsync(carroId, clienteId);
    }
}
