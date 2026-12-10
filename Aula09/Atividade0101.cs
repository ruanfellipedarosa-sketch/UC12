// 2. Fahrenheit para Celsius e Kelvin
Console.Write("Temperatura em Fahrenheit: ");
double fahrenheit = double.Parse(Console.ReadLine());
 
double celsius = (fahrenheit - 32) * 5 / 9;
double kelvin = celsius + 273.15;
 
Console.WriteLine($"{fahrenheit} F = {celsius} C");
Console.WriteLine($"{fahrenheit} F = {kelvin} K");