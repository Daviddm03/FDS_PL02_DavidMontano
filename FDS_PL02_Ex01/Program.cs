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

/*
-------------------- TESTES EXECUTADOS --------------------

Teste 01
Entrada: 5
Resultado esperado:
    1 2 3 4 5
    Soma: 15
    Múltiplos de 3: 1
Resultado obtido: Conforme o esperado.

Teste 02
Entrada: 1
Resultado esperado:
    1
    Soma: 1
    Múltiplos de 3: 0
Resultado obtido: Conforme o esperado.

Teste 03
Entrada: 50
Resultado esperado:
    Sequência de 1 a 50
    Soma: 1275
    Múltiplos de 3: 16
Resultado obtido: Conforme o esperado.

Teste 04
Entradas: 0; 51; abc; 3
Resultado esperado:
    Três avisos de entrada inválida
    1 2 3
    Soma: 6
    Múltiplos de 3: 1
Resultado obtido: Conforme o esperado.

Teste 05 (Adicional)
Entrada: 9
Resultado esperado:
    1 2 3 4 5 6 7 8 9
    Soma: 45
    Múltiplos de 3: 3
Resultado obtido: Conforme o esperado.

-----------------------------------------------------------
*/