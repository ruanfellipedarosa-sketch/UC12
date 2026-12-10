int secreto = 7;
int palpite, tentativas = 0;
 
do
{
    Console.Write("Seu palpite (1 a 10): ");
    palpite = int.Parse(Console.ReadLine());
 
    tentativas++;
 
    if (palpite != secreto)
    {
        Console.WriteLine("Errou, tente de novo.");
    }
 
} while (palpite != secreto);
 
Console.WriteLine($"Acertou em {tentativas} tentativa(s)!");