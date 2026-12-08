using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

decimal saldo = 0;
int numRefeições = 0;
decimal totalGasto = 0;
bool valido;
bool sair = false;
int opcao;
const decimal pratoDia = 3.20m;
const decimal vegetariano = 3.00m;
const decimal sopa = 0.80m;

do
{
    Console.WriteLine("=== CARTÃO DA CANTINA ===");
    Console.WriteLine("1 - Carregar");
    Console.WriteLine("2 - Comprar");
    Console.WriteLine("3 - Consultar");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: > ");
    valido = int.TryParse(Console.ReadLine(), out opcao) && opcao >= 0 && opcao <= 3;

    if (!valido)
    {
        Console.WriteLine("Escolha uma opção válida!");
        continue;
    }

    switch(opcao)
    {
        case 1:
            decimal valor;
            do
            {
                Console.Write("Valor a carregar (1€ a 50€): > ");
                valido = decimal.TryParse(Console.ReadLine(), out valor) && valor >= 1 && valor <= 50;

                if (!valido)
                    Console.WriteLine("Carregue um valor válido (1€ a 50€)!");
            } 
            while (!valido);
            saldo += valor;
            Console.WriteLine($"Carregamento concluido com sucesso.\nSaldo atual: {saldo:F2}€");
            break;
        case 2:
            int refeicao;
            decimal preco = 0;
            Console.WriteLine("1 - Prato do dia 3,20€");
            Console.WriteLine("2 - Vegetariano 3,00€");
            Console.WriteLine("3 - Sopa 0,80€");
            Console.Write("Refeição: > ");

            valido = int.TryParse(Console.ReadLine(), out refeicao) && refeicao >= 1 && refeicao <= 3;
            if(!valido)
            {
                Console.WriteLine("Refeição inexistente!");
                break;
            }
            switch(refeicao)
            {
                case 1:
                    preco = pratoDia;
                    break;
                case 2:
                    preco = vegetariano;
                    break;
                case 3:
                    preco = sopa;
                    break;
                default:
                    break;
            }
            if (saldo < preco)
                Console.WriteLine($"Saldo insuficiente!\nSaldo atual: {saldo:F2}€");
            else
            {
                saldo -= preco;
                numRefeições++;
                totalGasto += preco;
                Console.WriteLine($"Pagamento concluido com sucesso.\nSaldo atual: {saldo:F2}€");
            }
            break;
        case 3:
            Console.WriteLine($"Saldo atual: {saldo:F2}€");
            Console.WriteLine($"Refeições Compradas: {numRefeições}");
            Console.WriteLine($"Total gasto: {totalGasto:F2}€");
            break;
        case 0:
            string resposta;
            do
            {
                Console.Write("Tens a certeza que deseja sair (S/N)? ");
                resposta = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (resposta != "S" && resposta != "N")
                    Console.WriteLine("Resposta inválida (S/N)!");
            }
            while(resposta != "S" && resposta != "N");
            if (resposta == "S")
            {
                sair = true;
                Console.WriteLine($"A cantina fechou, até a próxima.\nSaldo atual: {saldo:F2}€");
            }
            break;
    }
}
while(!sair);

/*
-------------------- TESTES EXECUTADOS --------------------

Teste 01
Entradas: 1; 10; 2; 1; 3; 0; S
Resultado esperado:
    Saldo após carregamento: 10,00 EUR
    Saldo após compra: 6,80 EUR
    Refeições compradas: 1
    Total gasto: 3,20 EUR
    Saldo final: 6,80 EUR
Resultado obtido: Conforme o esperado.

Teste 02
Entradas: 2; 1; 0; S
Resultado esperado:
    Saldo insuficiente (0,00 EUR).
    Saldo final: 0,00 EUR
Resultado obtido: Conforme o esperado.

Teste 03
Entradas: 1; 0,50; 60; abc; 5
Resultado esperado:
    Três avisos de entrada inválida
    Saldo: 5,00 EUR
Resultado obtido: Conforme o esperado.

Teste 04
Entradas: 2; 9
Resultado esperado:
    Refeição inexistente.
Resultado obtido: Conforme o esperado.

Teste 05
Entradas: 0; x; n
Resultado esperado:
    A pergunta de confirmação repete-se após "x".
    O programa regressa ao menu após "n".
Resultado obtido: Conforme o esperado.

Teste 06
Entradas: 4; abc
Resultado esperado:
    Opção inexistente.
    O programa regressa ao menu após cada entrada.
Resultado obtido: Conforme o esperado.

Teste 07 (Adicional)
Entradas: 1; 10; 2; 1; 2; 1; 3; 0; S
Resultado esperado:
    Saldo após carregamento: 10,00 EUR
    Saldo após primeira compra: 6,80 EUR
    Saldo após segunda compra: 3,60 EUR
    Refeições compradas: 2
    Total gasto: 6,40 EUR
    Saldo final: 3,60 EUR
Resultado obtido: Conforme o esperado.

-----------------------------------------------------------
*/