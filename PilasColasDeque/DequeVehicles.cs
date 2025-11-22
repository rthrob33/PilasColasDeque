using System;

public class VehNode
{
    public string Plate;
    public string Type;
    public string Hour;
    public VehNode Next;
    public VehNode Prev;
}

public class VehicleDeque
{
    private VehNode front;
    private VehNode back;
    private int count = 0;

    public void PushFront(string plate, string type, string hour)
    {
        var nn = new VehNode { Plate = plate, Type = type, Hour = hour, Next = front };
        if (front == null) front = back = nn;
        else { front.Prev = nn; front = nn; }
        count++;
    }

    public void PushBack(string plate, string type, string hour)
    {
        var nn = new VehNode { Plate = plate, Type = type, Hour = hour, Prev = back };
        if (back == null) front = back = nn;
        else { back.Next = nn; back = nn; }
        count++;
    }

    public void PopFront()
    {
        if (front == null) return;
        Console.WriteLine($"Vehículo saliendo: {front.Plate}");
        front = front.Next;
        if (front != null) front.Prev = null; else back = null;
        count--;
    }

    public void MostrarEstadoFinal()
    {
        Console.WriteLine("\nVehículos restantes:");
        var aux = front;
        while (aux != null)
        {
            Console.WriteLine($"{aux.Plate} - {aux.Type} (ingreso {aux.Hour})");
            aux = aux.Next;
        }
    }

    // NUEVOS
    public int GetCount() => count;

    public void PrintAll()
    {
        Console.WriteLine("Deque vehículos (frente -> final):");
        var aux = front;
        while (aux != null)
        {
            Console.WriteLine($"- {aux.Plate}: {aux.Type}, {aux.Hour}");
            aux = aux.Next;
        }
        Console.WriteLine();
    }

    public void PeekFront()
    {
        if (front == null) Console.WriteLine("Deque vacío (front).");
        else Console.WriteLine($"Front: {front.Plate} - {front.Type} ({front.Hour})");
    }

    public void PeekBack()
    {
        if (back == null) Console.WriteLine("Deque vacío (back).");
        else Console.WriteLine($"Back: {back.Plate} - {back.Type} ({back.Hour})");
    }
}
