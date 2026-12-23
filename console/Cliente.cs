namespace ConsoleApp1;

public class Cliente : Pessoa
{
    public Cliente()
    { }

    public Cliente(string cpf, string email, string phone, string idadenasc, string nome, Adress adress) : base(cpf, email, phone, idadenasc, nome, adress)
    {
    }
}