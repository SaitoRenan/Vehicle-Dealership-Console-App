namespace Concessionaria.Models;

public class Carro
{
    public int Id { get; set; }
    public string Marca { get; set; } = "";
    public string Modelo { get; set; } = "";
    public int Ano { get; set; }
    public string Cor { get; set; } = "";
    public string Placa { get; set; } = "";
    public int Km { get; set; }
    public decimal Preco { get; set; }
    public string Situacao { get; set; } = ""; // Disponível, Reservado ou Vendido
    public int? ReservaClienteId { get; set; }
    public string? ReservaCliente { get; set; }
}

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public DateOnly Nascimento { get; set; }
    public string Telefone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Cidade { get; set; } = "";
    public int Compras { get; set; }
}

public class Venda
{
    public int Id { get; set; }
    public DateOnly Data { get; set; }
    public string Carro { get; set; } = "";
    public string Placa { get; set; } = "";
    public string Cliente { get; set; } = "";
    public decimal Preco { get; set; }
    public decimal Entrada { get; set; }
    public int Parcelas { get; set; }
    public decimal JurosMes { get; set; }
    public decimal ValorParcela { get; set; }
}

public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string SenhaHash { get; set; } = "";
}

/// <summary>O resultado da conta do financiamento.</summary>
public record Financiamento(decimal Financiado, decimal ValorParcela, decimal TotalPago, decimal TotalDeJuros);
