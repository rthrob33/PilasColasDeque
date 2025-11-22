using System;

public class WindowNode
{
    public string Name;
    public string Time;
    public string User;
    public WindowNode Next;
}

public class WindowStack
{
    private WindowNode top;
    private int count = 0;

    public void Push(string name, string time, string user)
    {
        var nn = new WindowNode { Name = name, Time = time, User = user, Next = top };
        top = nn;
        count++;
        Console.WriteLine($"Abriendo ventana: {name}");
        MostrarActiva();
    }

    public void Pop()
    {
        if (top == null) return;
        Console.WriteLine($"Cerrando ventana: {top.Name}");
        top = top.Next;
        count--;
        MostrarActiva();
    }

    public void MostrarActiva()
    {
        if (top == null)
            Console.WriteLine("(No hay ventanas activas)");
        else
            Console.WriteLine($"Ventana activa: {top.Name}");
        Console.WriteLine($"Total en historial: {count}\n");
    }

    // NUEVO
    public int GetCount() => count;

    // NUEVO: imprime todo el stack desde la cima hacia abajo
    public void PrintAll()
    {
        Console.WriteLine("Historial de ventanas (de arriba a abajo):");
        var aux = top;
        while (aux != null)
        {
            Console.WriteLine($"- {aux.Name} (abierta: {aux.Time}, usuario: {aux.User})");
            aux = aux.Next;
        }
        Console.WriteLine();
    }
}