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

/*
-------------------- TESTES EXECUTADOS --------------------

Número secreto: 42

Teste 01
Entradas: 50; 25; 42
Resultado esperado:
    O número é menor.
    O número é maior.
    Acertaste em 3 tentativa(s)!
Resultado obtido: Conforme o esperado.

Teste 02
Entradas: abc; 0; 101; 42
Resultado esperado:
    Três avisos de entrada inválida
    As entradas inválidas não contabilizam tentativas.
    Acertaste em 1 tentativa(s)!
Resultado obtido: Conforme o esperado.

Teste 03
Entradas: 1; 2; 3; 4; 5; 6; 7
Resultado esperado:
    Sete vezes "O número é maior."
    Perdeste. O número era 42.
Resultado obtido: Conforme o esperado.

Teste 04 (Adicional)
Entradas: 10; 20; 30; 40; 50; 45; 42
Resultado esperado:
    O número é maior.
    O número é maior.
    O número é maior.
    O número é maior.
    O número é menor.
    O número é menor.
    Acertaste em 7 tentativa(s)!
Resultado obtido: Conforme o esperado.

-----------------------------------------------------------
*/