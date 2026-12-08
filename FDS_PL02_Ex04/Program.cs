using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

int numAlunos = 0;
bool valido;
decimal media = 0;
decimal soma = 0;
int reprovados = 0;
int aprovados = 0;
decimal maiorNota = 0;
decimal menorNota = 20;

do
{
    Console.Write("Número de alunos (1 a 30): ");
    valido = int.TryParse(Console.ReadLine(), out numAlunos) && numAlunos >= 1 && numAlunos <= 30;

    if (numAlunos < 1 || numAlunos > 30 || !valido)
        Console.WriteLine("Escreva um número inteiro (1 a 30)");
}
while(!valido);

for (int aluno = 1; aluno <= numAlunos; aluno++)
{
    decimal nota;
    do
    {
        Console.Write($"Nota do aluno {aluno} (0 a 20): ");
        valido = decimal.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 20;
        if (nota < 0 || nota > 20 || !valido)
            Console.WriteLine("Escreva uma nota válida (0 a 20).");
    }
    while(!valido);
    soma += nota;
    media = soma / numAlunos;
    if (nota >= 9.5m)
        aprovados++;
    else
        reprovados++;
    if (nota > maiorNota)
        maiorNota = nota;
    if (nota < menorNota)
        menorNota = nota;
}
Console.WriteLine($"Média: {media:F2}");
Console.WriteLine($"Número de alunos aprovados: {aprovados}");
Console.WriteLine($"Número de alunos reprovados: {reprovados}");
Console.WriteLine($"Maior nota: {maiorNota:F1}");
Console.WriteLine($"Menor nota: {menorNota:F1}");

/*
-------------------- TESTES EXECUTADOS --------------------

Teste 01
Número de alunos: 3
Notas: 12; 8; 15,5
Resultado esperado:
    Média: 11,83
    Número de alunos aprovados: 2
    Número de alunos reprovados: 1
    Maior nota: 15,5
    Menor nota: 8,0
Resultado obtido: Conforme o esperado.

Teste 02
Número de alunos: 1
Notas: 9,5
Resultado esperado:
    Média: 9,50
    Número de alunos aprovados: 1
    Número de alunos reprovados: 0
    Maior nota: 9,5
    Menor nota: 9,5
Resultado obtido: Conforme o esperado.

Teste 03
Número de alunos: 2
Notas: 21; abc; 0; 20
Resultado esperado:
    Dois avisos de entrada inválida
    Média: 10,00
    Número de alunos aprovados: 1
    Número de alunos reprovados: 1
    Maior nota: 20,0
    Menor nota: 0,0
Resultado obtido: Conforme o esperado.

Teste 04
Número de alunos: 0; 31; 2
Resultado esperado:
    Dois avisos de entrada inválida
    O programa aceita 2 alunos e solicita as notas.
Resultado obtido: Conforme o esperado.

Teste 05 (Adicional)
Número de alunos: 4
Notas: 9,4; 9,5; 10; 15
Resultado esperado:
    Média: 10,98
    Número de alunos aprovados: 3
    Número de alunos reprovados: 1
    Maior nota: 15,0
    Menor nota: 9,4
Resultado obtido: Conforme o esperado.

-----------------------------------------------------------
*/