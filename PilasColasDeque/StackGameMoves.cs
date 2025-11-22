using System;

public class MoveNode
{
    public string Action;
    public string Position;
    public int Time;
    public MoveNode Next;
}

public class MoveStack
{
    private MoveNode top;
    private int count = 0;

    public void Push(string action, string pos, int time)
    {
        var nn = new MoveNode { Action = action, Position = pos, Time = time, Next = top };
        top = nn;
        count++;
    }

    public void Pop()
    {
        if (top == null) return;
        Console.WriteLine($"Deshaciendo movimiento: {top.Action} en {top.Position}");
        top = top.Next;
        count--;
        MostrarActual();
    }

    public void MostrarActual()
    {
        if (top == null)
            Console.WriteLine("No hay movimientos.");
        else
            Console.WriteLine($"Movimiento actual: {top.Action} en {top.Position}");
        Console.WriteLine($"Movimientos restantes: {count}\n");
    }

    // NUEVOS
    public int GetCount() => count;

    public void PrintAll()
    {
        Console.WriteLine("Movimientos (tope -> fondo):");
        var aux = top;
        while (aux != null)
        {
            Console.WriteLine($"- {aux.Action} en {aux.Position} (t={aux.Time}s)");
            aux = aux.Next;
        }
        Console.WriteLine();
    }
}
