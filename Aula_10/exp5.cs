double conta, total, pessoa;
int pessoas;
 
Console.Write("Valor da conta: ");
conta = double.Parse(Console.ReadLine());
 
Console.Write("Numero de pessoas: ");
pessoas = int.Parse(Console.ReadLine());
 
total = conta + (conta * 10 / 100);
pessoa = total / pessoas;
 
Console.WriteLine($"Total com 10%: {total}");
Console.WriteLine($"Cada pessoa paga: {pessoa}");