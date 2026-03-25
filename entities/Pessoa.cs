namespace Entities;

public class Pessoa
{   
    public string Nome;
    public int Idade;

    public Pessoa(string Nome, int Idade)
    {
        this.Nome = Nome;
        this.Idade = Idade;
    }     
    private void Apresentar()
    {
        Console.WriteLine($"Seu nome é {Nome} e você possui {Idade} anos!");
    }

    public void Verify()
{
    if (Idade < 0 || Idade > 100)
    {
        Console.WriteLine("Idades precisam ser de 1 até 100");
    }
    else if (Idade < 18)
    {
        Console.WriteLine("Perdão porem você não é apto a usar nosso sistema");
    }
    else
    {
        Apresentar();            
    }
}
}