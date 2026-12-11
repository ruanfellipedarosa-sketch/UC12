Console.Write("Meta: ");
double meta = double.Parse(Console.ReadLine());

Console.Write("Depósito mensal: ");
double deposito = double.Parse(Console.ReadLine());

double saldo = 0;
int mes = 0;

while (saldo < meta)
{
    saldo += deposito;
    mes++;

    Console.WriteLine($"Mês {mes}: {saldo}");
}

Console.WriteLine($"Meta em {mes} meses, com {saldo}");