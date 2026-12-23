namespace ConsoleApp1;

public class Pessoa : Adress
{
    public string cpf {get; set;}
    public string email    {get; set;}
    public string phone     {get; set;}
    public string idadenasc  {get; set;}
    public string nome     {get; set;}
    public Adress adress   {get; set;}
    

    public Pessoa()
    { }

    public Pessoa(string cpf, string email, string phone, string idadenasc,  string nome,  Adress adress)
    {
        this.cpf = cpf;
        this.email = email;
        this.phone = phone;
        this.idadenasc = idadenasc;
        this.nome = nome;
        this.adress = adress;
    }

    public override string ToString()
    {
        return
            $"{nameof(cpf)}: {cpf}, {nameof(email)}: {email}, {nameof(phone)}: {phone}, {nameof(idadenasc)}: {idadenasc}, {nameof(nome)}: {nome}, {nameof(adress)}: {adress}";
    }
}