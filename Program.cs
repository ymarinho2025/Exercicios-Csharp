using Entities;

Console.WriteLine("---------------------------");
Console.Write("Qual seu nome? ");
string nome = Console.ReadLine() ?? "";

Console.Write("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine() ?? "0");

Pessoa p = new Pessoa(nome, idade);
p.Verify();

Console.WriteLine("---------------------------");

Console.WriteLine("Seja bem vindo ao C# Learning, digite:\n1) usar Calculadora\n2) usar Lista\n3) usar Switch\n4) usar For\n5) usar While\n6) usar Do");
int quest = int.Parse(Console.ReadLine() ?? "0");

Calculo c = new Calculo();
Metodos met = new Metodos();
Lista list = new Lista();

if (quest == 1)
{
    c.Calculadora();
}
else if (quest == 2)
{
    Console.WriteLine("---------------------------");
    list.MostrarLista();

    Console.Write("Digite o numero do index da lista: ");
    int index = int.Parse(Console.ReadLine() ?? "0");
    list.Index = index;

    list.LocalizarItem();
    Console.WriteLine("---------------------------");
}
else if (quest == 3)
{
    met.Pessoas = "José";
    Console.WriteLine("---------------------------");
    met.Switch();
    Console.WriteLine("---------------------------");
}
else if (quest == 4)
{
    Console.WriteLine("---------------------------");
    met.For();
    Console.WriteLine("---------------------------");
}
else if (quest == 5)
{
    Console.WriteLine("---------------------------");
    met.While();
    Console.WriteLine("---------------------------");
}
else if (quest == 6)
{
    Console.WriteLine("---------------------------");
    met.Do();
    Console.WriteLine("---------------------------");
}