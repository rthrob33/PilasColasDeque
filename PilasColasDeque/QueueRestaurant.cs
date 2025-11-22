using System;

public class ClientNode
{
    public int Order;
    public string Name;
    public string Type;
    public ClientNode Next;
}

public class RestaurantQueue
{
    private ClientNode front;
    private ClientNode rear;
    private int count = 0;

    public void Enqueue(int order, string name, string type)
    {
        var nn = new ClientNode { Order = order, Name = name, Type = type, Next = null };
        if (rear == null) front = rear = nn;
        else { rear.Next = nn; rear = nn; }
        count++;
    }

    public void Dequeue()
    {
        if (front == null) return;
        Console.WriteLine($"Atendiendo cliente: {front.Name} (orden {front.Order}, tipo: {front.Type})");
        front = front.Next;
        if (front == null) rear = null;
        count--;
    }

    public void Peek()
    {
        if (front == null) Console.WriteLine("No hay clientes.");
        else Console.WriteLine($"Siguiente cliente: {front.Name} (orden {front.Order}, tipo {front.Type})");
        Console.WriteLine($"Clientes restantes: {count}\n");
    }

    // NUEVOS
    public int GetCount() => count;

    public void PrintAll()
    {
        Console.WriteLine("Cola de clientes (frente -> final):");
        var aux = front;
        while (aux != null)
        {
            Console.WriteLine($"- Orden {aux.Order}: {aux.Name} ({aux.Type})");
            aux = aux.Next;
        }
        Console.WriteLine();
    }
}
