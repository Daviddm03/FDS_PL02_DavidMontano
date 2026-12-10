bool valido;
int altura;

do
{
    Console.Write("Altura (1 a 15): > ");
    valido = int.TryParse(Console.ReadLine(), out altura) && altura >= 1 && altura <= 15;

    if (!valido)
        Console.WriteLine("Número inválido (1 a 15).");
}
while(!valido);
for (int i = 0; i < altura; i++)
{
    for (int k = 0; k < i + 1; k++)
        Console.Write("* ");
    Console.WriteLine();
}
int limite = Math.Min(altura, 15);
for (int n = 0; n < limite; n++)
{
    for (int m = 0; m < limite; m++)
    {
        int valor = (m + 1) * (n + 1);
        Console.Write($"{valor,4}");
    }
    Console.WriteLine();
}