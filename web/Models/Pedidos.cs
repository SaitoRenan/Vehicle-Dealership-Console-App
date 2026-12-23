using System.ComponentModel.DataAnnotations;

namespace Concessionaria.Models;

// O que a tela manda para a API. As regras em [ ] são conferidas antes de o Controller rodar.

public record CarroPedido(
    [Required(ErrorMessage = "Escreva a marca."), StringLength(40, ErrorMessage = "Marca longa demais.")] string Marca,
    [Required(ErrorMessage = "Escreva o modelo."), StringLength(60, ErrorMessage = "Modelo longo demais.")] string Modelo,
    [Range(1900, 2100, ErrorMessage = "Confira o ano.")] int Ano,
    [Required(ErrorMessage = "Escolha a cor."), StringLength(20, ErrorMessage = "Cor longa demais.")] string Cor,
    [Required(ErrorMessage = "Escreva a placa."), RegularExpression("^[A-Za-z]{3}-?[0-9][A-Za-z0-9][0-9]{2}$", ErrorMessage = "Placa no formato ABC1D23 ou ABC-1234.")] string Placa,
    [Range(0, 2_000_000, ErrorMessage = "Confira a quilometragem.")] int Km,
    [Range(1, 50_000_000, ErrorMessage = "O preço precisa ser maior que zero.")] decimal Preco) : IValidatableObject
{
    // Uma regra que muda com o tempo não cabe no [Range]: o carro pode ser no máximo do ano que vem.
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        if (Ano > DateTime.Today.Year + 1) yield return new ValidationResult("O ano está no futuro.");
    }
}

public record ClientePedido(
    [Required(ErrorMessage = "Escreva o nome."), StringLength(80, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva o CPF."), Cpf] string Cpf,
    DateOnly Nascimento,
    [Required(ErrorMessage = "Escreva o telefone."), StringLength(20, ErrorMessage = "Telefone longo demais.")] string Telefone,
    [Required(ErrorMessage = "Escreva o e-mail."), EmailAddress(ErrorMessage = "Confira o e-mail."), StringLength(120, ErrorMessage = "E-mail longo demais.")] string Email,
    [Required(ErrorMessage = "Escreva a cidade."), StringLength(80, ErrorMessage = "Cidade longa demais.")] string Cidade) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        if (Nascimento > hoje.AddYears(-18)) yield return new ValidationResult("O cliente precisa ter 18 anos ou mais.");
        if (Nascimento < hoje.AddYears(-120)) yield return new ValidationResult("Confira a data de nascimento.");
    }
}

public record ReservaPedido([Range(1, int.MaxValue, ErrorMessage = "Escolha o cliente.")] int ClienteId);

public record VendaPedido(
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o carro.")] int CarroId,
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o cliente.")] int ClienteId,
    [Range(1, 50_000_000, ErrorMessage = "O preço precisa ser maior que zero.")] decimal Preco,
    [Range(0, 50_000_000, ErrorMessage = "Confira a entrada.")] decimal Entrada,
    [Range(0, 72, ErrorMessage = "O financiamento vai de 1 a 72 parcelas.")] int Parcelas,
    [Range(0, 15, ErrorMessage = "Confira os juros.")] decimal JurosMes);

public record EntrarPedido(
    [Required(ErrorMessage = "Escreva o usuário.")] string Usuario,
    [Required(ErrorMessage = "Escreva a senha.")] string Senha);
