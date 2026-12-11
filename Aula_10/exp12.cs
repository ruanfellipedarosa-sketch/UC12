double peso, altura, imc;
 
Console.Write("Digite o seu peso: ");
peso = double.Parse(Console.ReadLine());
Console.Write("Digite a sua altura: ");
altura = double.Parse(Console.ReadLine());
imc = peso / (altura * altura);
 
if (imc >= 30)
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Você está classificado em obesidade");
}
else if (imc >= 25)
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Você está classificado em sobrepeso");
}
else if (imc >= 18.5)
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Você está classificado em peso normal");
}
else
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Você está classificado em abaixo do peso");
}