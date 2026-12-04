const string pin = "2468";
bool acertou = false;
int numeroTentativas = 2;


for (int tentativa = 1; tentativa <= 3; tentativa++, numeroTentativas--)
{
    Console.Write($"Digite o PIN (tentativa {tentativa} de 3): ");
    string? pinRead = Console.ReadLine()?.Trim();

    if (pinRead != pin)
    {
        if (numeroTentativas > 0)
            Console.WriteLine($"PIN errado. Restam {numeroTentativas} tentativa(s).");
    }
    else
    {
        acertou = true;
        break;
    }
}

if (acertou)
    Console.WriteLine("Acesso permitido!");
else
    Console.WriteLine("Cartão bloqueado!");