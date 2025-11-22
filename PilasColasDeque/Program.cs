class Program
{
    static void Main()
    {
        Console.WriteLine("=========== PILA 1 ===========");
        var ws = new WindowStack();
        ws.Push("Inicio", "10:00", "Roberto");
        ws.Push("Reportes", "10:02", "Roberto");
        ws.Push("Ajustes", "10:03", "Roberto");
        ws.Push("Perfil", "10:05", "Roberto");
        ws.Push("Ayuda", "10:06", "Roberto");
        ws.Push("Acerca de", "10:07", "Roberto");

        ws.Pop();
        ws.Pop();
        ws.Pop();

        Console.WriteLine("Resumen Pila Ventanas:");
        ws.PrintAll();
        Console.WriteLine($"Total en historial final: {ws.GetCount()}\n");

        Console.WriteLine("=========== PILA 2 ===========");
        var ms = new MoveStack();
        ms.Push("mover", "X1", 1);
        ms.Push("saltar", "X2", 2);
        ms.Push("atacar", "X3", 3);
        ms.Push("mover", "X4", 4);
        ms.Push("saltar", "X5", 5);
        ms.Push("mover", "X6", 6);
        ms.Push("atacar", "X7", 7);
        ms.Push("mover", "X8", 8);

        ms.Pop();
        ms.Pop();
        ms.Pop();
        ms.Pop();

        Console.WriteLine("Resumen Movimientos:");
        ms.PrintAll();
        Console.WriteLine($"Movimientos restantes: {ms.GetCount()}\n");

        Console.WriteLine("=========== COLA 1 ===========");
        var rq = new RestaurantQueue();
        rq.Enqueue(1, "Ana", "Desayuno");
        rq.Enqueue(2, "Luis", "Almuerzo");
        rq.Enqueue(3, "Carlos", "Cena");
        rq.Enqueue(4, "Maria", "Desayuno");
        rq.Enqueue(5, "Jose", "Almuerzo");
        rq.Enqueue(6, "Pedro", "Cena");
        rq.Enqueue(7, "Diana", "Cena");
        rq.Enqueue(8, "Oscar", "Almuerzo");
        rq.Enqueue(9, "Elena", "Desayuno");

        rq.Dequeue();
        rq.Dequeue();
        rq.Dequeue();
        rq.Dequeue();
        rq.Peek();

        rq.PrintAll();
        Console.WriteLine($"Clientes totales restantes: {rq.GetCount()}\n");

        Console.WriteLine("=========== COLA 2 ===========");
        var wq = new WarehouseQueue();
        wq.Enqueue("P01", "FedEx", 10);
        wq.Enqueue("P02", "UPS", 5);
        wq.Enqueue("P03", "DHL", 7);
        wq.Enqueue("P04", "Amazon", 2);
        wq.Enqueue("P05", "CargoExp", 11);
        wq.Enqueue("P06", "Estafeta", 3);
        wq.Enqueue("P07", "Jet", 8);

        wq.Dequeue();
        wq.Dequeue();
        wq.Dequeue();

        wq.MostrarPendiente();
        Console.WriteLine($"Peso pendiente total: {wq.PesoPendiente()}\n");

        wq.PrintAll();
        Console.WriteLine($"Paquetes totales restantes: {wq.GetCount()}\n");

        Console.WriteLine("=========== DEQUE 1 ===========");
        var id = new ImageDeque();
        id.PushBack("img1", "720p", "2020");
        id.PushBack("img2", "1080p", "2020");
        id.PushBack("img3", "1080p", "2021");
        id.PushBack("img4", "4K", "2022");
        id.PushBack("img5", "4K", "2023");

        id.PopFront();
        id.PopFront();

        id.PushFront("newImg", "8K", "2024");

        id.PrintAll();
        Console.WriteLine($"Imágenes en deque: {id.GetCount()}\n");

        Console.WriteLine("=========== DEQUE 2 ===========");
        var vd = new VehicleDeque();
        vd.PushFront("P001", "auto", "6:00");
        vd.PushBack("M020", "moto", "6:02");
        vd.PushFront("C540", "camion", "6:03");
        vd.PushBack("A777", "auto", "6:04");

        vd.PopFront();
        vd.PopFront();
        vd.PopFront();

        vd.PushBack("X999", "moto", "6:10");
        vd.PushBack("B123", "auto", "6:11");

        vd.PrintAll();
        Console.WriteLine($"Vehículos en deque: {vd.GetCount()}\n");
    }
}
