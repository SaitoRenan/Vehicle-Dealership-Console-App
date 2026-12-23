namespace ConsoleApp1;

public class Carro
{
    public string nomeauto { get; set; }
    public DateTime anoauto { get; set; }
    public string codigoauto { get; set; }
    public string precoauto { get; set; }
    
    public Carro()
    {}

    public Carro(string nomeauto, DateTime anoauto, string codigoauto, string precoauto)
    {
        this.nomeauto = nomeauto;
        this.anoauto = anoauto;
        this.codigoauto = codigoauto;
        this.precoauto = precoauto;
    }

    public override string ToString()
    {
        return
            $"{nameof(nomeauto)}: {nomeauto}, {nameof(anoauto)}: {anoauto}, {nameof(codigoauto)}: {codigoauto}, {nameof(precoauto)}: {precoauto}";
    }
}