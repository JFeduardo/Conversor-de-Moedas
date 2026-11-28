Console.OutputEncoding = System.Text.Encoding.UTF8;


decimal dolar = 5.92m;
decimal euro = 6.00m;
while (true)
{
    Console.WriteLine("\nEscolha a moeda base:");
    Console.WriteLine("1-R$ Real");
    Console.WriteLine("2-US$ Dolar");
    Console.WriteLine("3- €   Euro");
    Console.WriteLine("4- Sair");




    if (!int.TryParse(Console.ReadLine(), out int opcao))
    {
        Console.WriteLine("Digite apenas numeros!");
        continue;


    }

    if (opcao == 4) break;

    if (!decimal.TryParse(Console.ReadLine(), out decimal valor))
    {
        Console.WriteLine("Valor inválido!");
       continue;
    }

    if (opcao == 1)
    {
        decimal valorEmDolar = valor / dolar;
        Console.WriteLine($"Em dolar: US$ {valorEmDolar:F2}");

        decimal valorEmEuro = valor / euro;
        Console.WriteLine($"Em euro:  €  {valorEmEuro:F2}");
        //aqui : converter o valor do real para dólar e para euro

    }

    else if (opcao == 2)
    {
        decimal valorEmReal = valor * dolar;
        Console.WriteLine($"Em Real: R$ {valorEmReal:F2}");

        decimal valorEmEuro = valorEmReal / euro;
        Console.WriteLine($"Em Euro: € {valorEmEuro:F2}");

        //aqui : converter o valor de dolar para real e para euro
    }


    else if (opcao == 3)
    {
        decimal valorEmReal = valor * euro;
        Console.WriteLine($"Em Real: R$ {valorEmReal:F2}");

        decimal valorEmDolar = valorEmReal / dolar;
        Console.WriteLine($"Em Dolar: US$ {valorEmDolar:F2}");

        //aqui : converter o valor de euro para dolar e para real

    }

}



