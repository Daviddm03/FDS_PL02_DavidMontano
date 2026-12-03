int numero;
bool valido;

do
{
    Console.Write("N (1 a 50): > ");
    valido = int.TryParse(Console.ReadLine(), out numero) && numero >= 1 && numero <= 50;

    if (!valido)
        Console.WriteLine("Inválido: Escreva um número inteiro entre 1 e 50.");
}
while (!valido);

int soma = 0;
int multiplos = 0;
for (int i = 1; i <= numero; i++)
{
    Console.Write($"{i} ");
    soma += i;
    if (i % 3 == 0)
        multiplos++;
}

Console.WriteLine();
Console.WriteLine($"Soma: {soma}");
Console.WriteLine($"Múltiplos de 3: {multiplos}");