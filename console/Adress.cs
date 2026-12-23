namespace ConsoleApp1;

public class Adress
{
    public string lograduro {get; set;}
    public string bairro  {get; set;}
    public string cidade  {get; set;}
    public string uf   {get; set;}
    public string cep   {get; set;}
    public string rua {get; set;}
    public string numero  {get; set;}
    
    public Adress()
    {}

    public Adress(string logradouro, string bairro, string cidade, string uf, string cep)
    {
        this.lograduro = logradouro;
        this.bairro = bairro;
        this.cidade = cidade;
        this.uf = uf;
        this.cep = cep;
        this.rua = uf;
        this.numero = cep;
    }

    public override string ToString()
    {
        return
            $"{nameof(lograduro)}: {lograduro}, {nameof(bairro)}: {bairro}, {nameof(cidade)}: {cidade}, {nameof(uf)}: {uf}, {nameof(cep)}: {cep}, {nameof(rua)}: {rua}, {nameof(numero)}: {numero}";
    }
}