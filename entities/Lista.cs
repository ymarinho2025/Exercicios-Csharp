namespace Entities;

public class Lista
{
    public string[] frutas = { "Maça", "Banana", "Laranja"};
    public int Index;
public void MostrarLista()
{
        for (int i = 0; i < frutas.Length; i++)
    {
        Console.WriteLine($"{i + 1}) {frutas[i]}");
    }
}
public void LocalizarItem()
{
    int indexReal = Index - 1;

    if (indexReal >= 0 && indexReal < frutas.Length)
    {
        Console.WriteLine(frutas[indexReal]);
    }
    else
    {
        Console.WriteLine("Número inválido.");
    }
}
   
}

