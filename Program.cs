string? primeiroNome;
do
{
    Console.WriteLine("Qual seu primeiro nome?");
    primeiroNome = Console.ReadLine();
} while (string.IsNullOrEmpty(primeiroNome));

string? idadeInput;
do
{
    Console.WriteLine("Qual sua idade?");
    idadeInput = Console.ReadLine();
} while (string.IsNullOrEmpty(idadeInput));
int idade = int.Parse(idadeInput);

string? alturaInput;
do
{
    Console.WriteLine("Qual sua altura, em metros?");
    alturaInput = Console.ReadLine();
} while (string.IsNullOrEmpty(alturaInput));
float altura = float.Parse(alturaInput);

Console.WriteLine($"Olá {primeiroNome}, vocë tem {idade} anos e {altura} metros de altura.");