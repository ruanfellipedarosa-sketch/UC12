
using System.Numerics; //indica a biblioteca de numeros complexos 
 
double a, b, c, delta; // variaveis para os coeficientes e o delta

Complex raizDelta, x1, x2; // variaveis para a raiz do delta e as raizes da equacao
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: "); // solicita os valores de a, b e c
a = double.Parse(Console.ReadLine()); // leitura do valor de a
 
if (a == 0) // verifica se a é igual a 0
{
    Console.WriteLine("Uma equacao quadratica " + // imprime que a equacao quadratica
        "necessita que o valor de a " +  
        "seja diferente de 0"); 
    return;
}
 
b = double.Parse(Console.ReadLine()); // leitura do valor de b
c = double.Parse(Console.ReadLine()); // leitura do valor de c
 
delta = (b * b) - 4 * a * c; // calculo do delta
 
// Uma conta so, para qualquer delta
raizDelta = Complex.Sqrt(delta); // calcula a raiz do delta, mesmo que seja negativo
x1 = (-b + raizDelta) / (2 * a); // calcula a primeira raiz da equacao
x2 = (-b - raizDelta) / (2 * a); // calcula a segunda raiz da equacao
 
if (delta >= 0)// verifica se o delta é maior ou igual a 0
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +// imprime as raizes da equacao
        $"sao {x1.Real} e {x2.Real}."); // imprime apenas a parte real das raizes
}
else
{
    Console.WriteLine("Voce tem duas raizes complexas");// imprime que as raizes sao complexas
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");// imprime as raizes da equacao
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i"); // imprime a primeira raiz da equacao
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i"); // imprime a segunda raiz da equacao
}
 