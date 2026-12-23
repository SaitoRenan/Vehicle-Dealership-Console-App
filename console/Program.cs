using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ConsoleApp1;

Carro carro = new Carro();
int op = 70;
do
{
    Console.WriteLine($"Bom dia !");
    Console.WriteLine($"Bem-vindo a concessionaria");
    Console.WriteLine($"Escolha as opções (0-5)");
    Console.WriteLine($"1- Monza 2010");
    Console.WriteLine($"2- Uno 1993");
    Console.WriteLine($"3- Celta 2007");
    Console.WriteLine($"4- Kwid  2017");
    Console.WriteLine($"5- Pâmela 2018");
    Console.WriteLine($"0- Sair");
    op = Convert.ToInt32(Console.ReadLine());
    if (op == 1)
    {
        carro.nomeauto = "Monza";
        carro.anoauto = DateTime.FromOADate(2017);
        carro.codigoauto = "KTG-12345";
        carro.precoauto = "20.762 Reais";
    }
    if (op == 2)
    {
        carro.nomeauto = "Uno";
        carro.anoauto = DateTime.FromOADate(1993);
        carro.codigoauto = "LMP-12345";
        carro.precoauto = "10.762 Reais";
    }
    if (op == 3)
    {
        carro.nomeauto = "Celta";
        carro.anoauto = DateTime.FromOADate(2007);
        carro.codigoauto = "KGB-12345";
        carro.precoauto = "30.762 Reais";
    }
    if (op == 4)
    {
        carro.nomeauto = "Kwid";
        carro.anoauto = DateTime.FromOADate(2017);
        carro.codigoauto = "KTG-12345";
        carro.precoauto = "80.762 Reais";
    }
    if (op == 5)
    {
        carro.nomeauto = "Pâmela";
        carro.anoauto = DateTime.FromOADate(2017);
        carro.codigoauto = "PMP-12345";
        carro.precoauto = "110.762 Reais";
    }

    Console.WriteLine($"Seu carro escolhido é um {carro.nomeauto} do ano {carro.anoauto}, placa {carro.codigoauto} e preço de {carro.precoauto}");
    Console.WriteLine($"Assim que processado o pagamento ou financiamento seu veículo estará a caminho");
    Console.WriteLine($"Muito obrigado pela compra e tenha um ótimo dia !");
    
} while (op != 0);











