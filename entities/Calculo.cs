namespace Entities;

public class Calculo
{

public void Calculadora()
{
    while (true)
    {

        Console.WriteLine("--------------------------------------------");
        Console.Write("Digite o numero 1: ");
        int num1 = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Digite a operação (+, -, *, /): ");
        string op = Console.ReadLine() ?? "";

        Console.Write("Digite o numero 2: ");
        int num2 = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("--------------------------------------------");
        
        int result = 0;

        switch (op)
        {
            case "+":
                result = num1 + num2;
                break;

            case "-":
                result = num1 - num2;
                break;

            case "*":
                result = num1 * num2;
                break;

            case "/":
                if (num2 != 0)
                    result = num1 / num2;
                else
                {
                    Console.WriteLine("Erro: divisão por zero.");
                    Console.WriteLine();
                    continue;
                }
                break;

            default:
                Console.WriteLine("Operação invalida.");
                Console.WriteLine();
                continue;
        }

        Console.WriteLine($"Resultado = {result}");

        Console.WriteLine("\n1) Fazer mais um calculo\n2) Fechar a calculadora");
        int confirm = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine();
        if (confirm == 2)
        {
            break;
        }
        else if (confirm == 1)
        {
            continue;
        }
        else
        {
            Console.WriteLine("Opção inválida. Continuando a calculadora...");
            Console.WriteLine();
        }
    }
}   
}