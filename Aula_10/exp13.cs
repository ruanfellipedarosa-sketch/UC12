Console.Write("Quantas notas? ");
int n = int.Parse(Console.ReadLine());

double total = 0;

for (int i = 1; i <= n; i++)
{
    Console.Write($"Nota {i}: ");
    total += double.Parse(Console.ReadLine());
}

double media = total / n;

if (media >= 7)
    Console.WriteLine($"Média {media} — Aprovado");
else
    Console.WriteLine($"Média {media} — Reprovado");