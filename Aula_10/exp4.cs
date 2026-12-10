double largura, altura, area, perimetro;
 
Console.Write("Largura: ");
largura = double.Parse(Console.ReadLine());
 
Console.Write("Altura: ");
altura = double.Parse(Console.ReadLine());
 
area = largura * altura;
perimetro = 2 * (largura + altura);
 
Console.WriteLine($"Area: {area}");
Console.WriteLine($"Perimetro: {perimetro}");