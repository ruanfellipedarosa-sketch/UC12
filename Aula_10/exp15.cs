int opcao;

do
{
    Console.WriteLine("\n1 - Celsius para Fahrenheit");
    Console.WriteLine("2 - Tabuada");
    Console.WriteLine("3 - Maior de dois números");
    Console.WriteLine("0 - Sair");

    Console.Write("Opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Celsius: ");
            double c = double.Parse(Console.ReadLine());
            Console.WriteLine($"{c} C = {c * 1.8 + 32} F");
            break;

        case 2:
            Console.Write("Número: ");
            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
                Console.WriteLine($"{num} x {i} = {num * i}");
            break;

        case 3:
            Console.Write("Primeiro número: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Segundo número: ");
            double b = double.Parse(Console.ReadLine());

            if (a > b)
                Console.WriteLine($"O maior é {a}");
            else if (b > a)
                Console.WriteLine($"O maior é {b}");
            else
                Console.WriteLine("Os dois são iguais");
            break;

        case 0:
            Console.WriteLine("Até logo!");
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }

} while (opcao != 0);