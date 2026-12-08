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

/*
-------------------- TESTES EXECUTADOS --------------------

PIN correto: 2468

Teste 01
Entrada: 2468
Resultado esperado:
    Acesso permitido.
Resultado obtido: Conforme o esperado.

Teste 02
Entradas: 1111; 2468
Resultado esperado:
    Restam 2 tentativa(s).
    Acesso permitido.
Resultado obtido: Conforme o esperado.

Teste 03
Entradas: 1111; 2222; 3333
Resultado esperado:
    Restam 2 tentativa(s).
    Restam 1 tentativa(s).
    Cartão bloqueado.
Resultado obtido: Conforme o esperado.

Teste 04
Entrada: " 2468 " (com espaços)
Resultado esperado:
    Acesso permitido.
Resultado obtido: Conforme o esperado.

Teste 05
Entradas: 1111; 2222; 2468
Resultado esperado:
    Restam 2 tentativa(s).
    Restam 1 tentativa(s).
    Acesso permitido.
Resultado obtido: Conforme o esperado.

Teste 06 (Adicional)
Entradas: abcd; 1234; 2468
Resultado esperado:
    Restam 2 tentativa(s).
    Restam 1 tentativa(s).
    Acesso permitido.
Resultado obtido: Conforme o esperado.

-----------------------------------------------------------
*/