using System;

public class ImageNode
{
    public string Name;
    public string Resolution;
    public string Date;
    public ImageNode Next;
    public ImageNode Prev;
}

public class ImageDeque
{
    private ImageNode front;
    private ImageNode back;
    private int count = 0;

    public void PushBack(string name, string res, string date)
    {
        var nn = new ImageNode { Name = name, Resolution = res, Date = date };
        if (back == null) front = back = nn;
        else { back.Next = nn; nn.Prev = back; back = nn; }
        count++;
    }

    public void PopFront()
    {
        if (front == null) return;
        Console.WriteLine($"Desplazando izquierda, eliminada: {front.Name}");
        front = front.Next;
        if (front != null) front.Prev = null; else back = null;
        count--;
        MostrarActual();
    }

    public void PushFront(string name, string res, string date)
    {
        var nn = new ImageNode { Name = name, Resolution = res, Date = date, Next = front };
        if (front == null) front = back = nn;
        else { front.Prev = nn; front = nn; }
        count++;
        MostrarActual();
    }

    public void MostrarActual()
    {
        if (front == null) Console.WriteLine("No hay imágenes.");
        else Console.WriteLine($"Imagen actual: {front.Name} ({front.Resolution}, {front.Date})\n");
    }

    // NUEVOS
    public int GetCount() => count;

    public void PrintAll()
    {
        Console.WriteLine("Deque de imágenes (frente -> final):");
        var aux = front;
        while (aux != null)
        {
            Console.WriteLine($"- {aux.Name}: {aux.Resolution}, {aux.Date}");
            aux = aux.Next;
        }
        Console.WriteLine();
    }
}
