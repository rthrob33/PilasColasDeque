using System;

public class PackNode
{
    public string Code;
    public string Provider;
    public float Weight;
    public PackNode Next;
}

public class WarehouseQueue
{
    private PackNode front;
    private PackNode rear;
    private int count = 0;

    public void Enqueue(string code, string provider, float weight)
    {
        var nn = new PackNode { Code = code, Provider = provider, Weight = weight, Next = null };
        if (rear == null) front = rear = nn;
        else { rear.Next = nn; rear = nn; }
        count++;
    }

    public void Dequeue()
    {
        if (front == null) return;
        Console.WriteLine($"Procesando paquete: {front.Code} ({front.Provider}, {front.Weight}kg)");
        front = front.Next;
        if (front == null) rear = null;
        count--;
    }

    public void MostrarPendiente()
    {
        if (front == null) Console.WriteLine("No hay paquetes.");
        else Console.WriteLine($"Próximo paquete: {front.Code} ({front.Provider}, {front.Weight}kg)");
    }

    public float PesoPendiente()
    {
        float total = 0; var aux = front;
        while (aux != null) { total += aux.Weight; aux = aux.Next; }
        return total;
    }

    // NUEVOS
    public int GetCount() => count;

    public void PrintAll()
    {
        Console.WriteLine("Paquetes pendientes (frente -> final):");
        var aux = front;
        while (aux != null)
        {
            Console.WriteLine($"- {aux.Code}: {aux.Provider}, {aux.Weight}kg");
            aux = aux.Next;
        }
        Console.WriteLine();
    }
}
