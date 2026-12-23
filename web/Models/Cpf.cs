using System.ComponentModel.DataAnnotations;

namespace Concessionaria.Models;

/// <summary>Confere os dois dígitos finais do CPF. Uso: [Cpf] em cima do campo.</summary>
public class CpfAttribute() : ValidationAttribute("Confira o CPF.")
{
    public override bool IsValid(object? valor) => Certo(valor as string);

    public static string SoNumeros(string? texto) => new((texto ?? "").Where(char.IsAsciiDigit).ToArray());

    public static bool Certo(string? texto)
    {
        var n = SoNumeros(texto).Select(c => c - '0').ToArray();
        if (n.Length != 11 || n.Distinct().Count() == 1) return false; // 111.111.111-11 passa na conta, mas não existe
        return Digito(n, 9) == n[9] && Digito(n, 10) == n[10];
    }

    // Multiplica cada número por um peso que vai caindo até 2, soma e olha o resto por 11.
    private static int Digito(int[] n, int ate)
    {
        var soma = 0;
        for (var i = 0; i < ate; i++) soma += n[i] * (ate + 1 - i);
        var resto = soma * 10 % 11;
        return resto == 10 ? 0 : resto;
    }
}
