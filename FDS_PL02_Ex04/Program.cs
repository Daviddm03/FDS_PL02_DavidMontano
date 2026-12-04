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