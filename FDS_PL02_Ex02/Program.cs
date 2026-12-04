const int MaxTentativas = 7;
int secreto = Random.Shared.Next(1, 101); // 1 a 100
secreto = 42;

int numero;
int tentativas = 1;
bool acertou = false;

do
{
    Console.Write("Acerte o número secreto (0 a 100): > ");
    bool valido = int.TryParse(Console.ReadLine(), out numero) && numero >= 0 && numero <= 100;

    if (!valido)
    {
        Console.WriteLine("Inválido: Escreva um número inteiro entre 0 e 100. Esta tentativa não conta");
        continue;
    }
    if (numero < secreto)
    {
        Console.WriteLine("O número secreto é maior.");
        tentativas++;
    }
    else if (numero > secreto)
    {
        Console.WriteLine("O número secreto é menor.");
        tentativas++;
    }
    else
        acertou = true;
}
while(!acertou && tentativas <= MaxTentativas);

if (acertou)
    Console.WriteLine($"Acertaste em {tentativas} tentativa(s).");
else
    Console.WriteLine($"Perdeste. O número era {secreto}.");
