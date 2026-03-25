namespace Entities;

public class Metodos
{
    public string Pessoas;
    
public void Switch()
{
    switch (Pessoas) 
    {
        case "José":
        Console.WriteLine("Usuario no sistema");
        break;
        case "Arthur":
        Console.WriteLine("Usuario no sistema");
        break;
        case "Fernando":
        Console.WriteLine("Usuario inexistente");
        break;
    }
}

public void For()
{
  for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Metodo 'for'\n");
    Console.WriteLine($"Número : {i}");
}  
}

public void While()
{
  int n1 = 0;

    while (n1 < 5)
    {
        Console.WriteLine("Metodo 'While'\n");
        Console.WriteLine($"Número: {n1}");
        n1++;
    }
}

public void Do()
{
    int n2 = 0;

    do
    {
        Console.WriteLine("Metodo 'do'\n");
        Console.WriteLine($"Número: {n2}");
        n2++;
    } while (n2 < 5);

    }
}
