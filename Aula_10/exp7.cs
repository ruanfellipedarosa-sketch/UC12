int n, soma = 0;
 
Console.Write("N: ");
n = int.Parse(Console.ReadLine());
 
for (int i = 1; i <= n; i++)
{
    soma += i;
}
 
Console.WriteLine($"Soma de 1 ate {n}: {soma}");