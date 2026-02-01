using System.Diagnostics;
using System.Linq;

using Practica02_ColaAtraccion.Models;
using Practica02_ColaAtraccion.Services;

namespace Practica02_ColaAtraccion;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var system = new AttractionQueueSystem(capacity: 30);

        bool exit = false;
        while (!exit)
        {
            ShowHeader(system);
            ShowMenu();

            Console.Write("Opción: ");
            string? input = Console.ReadLine();
            Console.WriteLine();

            switch (input?.Trim())
            {
                case "1":
                    RegisterPerson(system);
                    break;
                case "2":
                    AssignNextSeat(system);
                    break;
                case "3":
                    ShowQueue(system);
                    break;
                case "4":
                    ShowAssignedSeats(system);
                    break;
                case "5":
                    Consult(system);
                    break;
                case "6":
                    RunBenchmark();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    Pause();
                    break;
            }
        }
    }

    private static void ShowHeader(AttractionQueueSystem system)
    {
        Console.Clear();
        Console.WriteLine("==========================================================");
        Console.WriteLine("  SISTEMA DE ASIGNACIÓN DE ASIENTOS - COLA FIFO (C# / POO) ");
        Console.WriteLine("==========================================================");
        Console.WriteLine($"Capacidad total: {system.Capacity} | Asignados: {system.SoldCount} | Disponibles: {system.AvailableCount} | En espera: {system.WaitingCount}");
        if (system.IsSoldOut) Console.WriteLine("ESTADO: COMPLETO (todos los asientos fueron asignados).");
        Console.WriteLine("----------------------------------------------------------");
    }

    private static void ShowMenu()
    {
        Console.WriteLine("[1] Registrar persona en la cola");
        Console.WriteLine("[2] Asignar asiento al siguiente (vende/ingresa)");
        Console.WriteLine("[3] Reporte: Ver cola de espera");
        Console.WriteLine("[4] Reporte: Ver asientos asignados");
        Console.WriteLine("[5] Consultar: por número de asiento o por ID");
        Console.WriteLine("[6] Benchmark: medir tiempo de Enqueue/Dequeue");
        Console.WriteLine("[0] Salir");
        Console.WriteLine();
    }

    private static void RegisterPerson(AttractionQueueSystem system)
    {
        if (system.IsSoldOut)
        {
            Console.WriteLine("No se pueden registrar más personas porque ya no hay asientos disponibles.");
            Pause();
            return;
        }

        Console.Write("Ingrese ID (cédula/código): ");
        string id = Console.ReadLine() ?? "";
        Console.Write("Ingrese nombre completo: ");
        string name = Console.ReadLine() ?? "";

        try
        {
            var person = new Person(id, name);
            system.Enqueue(person);
            Console.WriteLine();
            Console.WriteLine($"Registrado: {person.FullName}. Personas en espera: {system.WaitingCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Pause();
    }

    private static void AssignNextSeat(AttractionQueueSystem system)
    {
        try
        {
            var a = system.SellNextSeat();
            Console.WriteLine($"Asiento #{a.SeatNumber:00} asignado a: {a.Person.FullName} (ID: {a.Person.Id})");
            Console.WriteLine($"Hora de asignación: {a.AssignedTime:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();

            if (system.IsSoldOut)
            {
                Console.WriteLine(">> Todos los asientos han sido asignados. Puede revisar reportes y consultas.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Pause();
    }

    private static void ShowQueue(AttractionQueueSystem system)
    {
        var queue = system.GetWaitingQueueSnapshot();

        Console.WriteLine("REPORTE - COLA DE ESPERA (orden FIFO):");
        Console.WriteLine("-------------------------------------");

        if (queue.Count == 0)
        {
            Console.WriteLine("(sin personas en espera)");
            Pause();
            return;
        }

        int pos = 1;
        foreach (var p in queue)
        {
            Console.WriteLine($"{pos,2}. {p.FullName} | ID: {p.Id} | Llegada: {p.ArrivalTime:HH:mm:ss}");
            pos++;
        }

        Pause();
    }

    private static void ShowAssignedSeats(AttractionQueueSystem system)
    {
        var sold = system.GetSoldSeats();

        Console.WriteLine("REPORTE - ASIENTOS ASIGNADOS:");
        Console.WriteLine("-----------------------------");

        if (sold.Count == 0)
        {
            Console.WriteLine("(aún no se han asignado asientos)");
            Pause();
            return;
        }

        foreach (var a in sold.OrderBy(a => a.SeatNumber))
        {
            Console.WriteLine($"Asiento #{a.SeatNumber:00} -> {a.Person.FullName} (ID: {a.Person.Id}) | Llegó: {a.Person.ArrivalTime:HH:mm:ss} | Asignado: {a.AssignedTime:HH:mm:ss}");
        }

        Pause();
    }

    private static void Consult(AttractionQueueSystem system)
    {
        Console.WriteLine("CONSULTAS");
        Console.WriteLine("---------");
        Console.WriteLine("[1] Buscar por número de asiento");
        Console.WriteLine("[2] Buscar por ID de persona");
        Console.WriteLine();
        Console.Write("Opción: ");
        string? opt = Console.ReadLine();

        switch (opt?.Trim())
        {
            case "1":
                Console.Write("Ingrese número de asiento (1..30): ");
                if (int.TryParse(Console.ReadLine(), out int seatNum))
                {
                    var a = system.FindBySeatNumber(seatNum);
                    if (a is null) Console.WriteLine("No existe asignación para ese asiento (aún no asignado o fuera de rango).");
                    else Console.WriteLine($"Asiento #{a.SeatNumber:00} -> {a.Person.FullName} (ID: {a.Person.Id}), asignado {a.AssignedTime:yyyy-MM-dd HH:mm:ss}");
                }
                else
                {
                    Console.WriteLine("Número inválido.");
                }
                break;

            case "2":
                Console.Write("Ingrese ID: ");
                string id = Console.ReadLine() ?? "";
                var b = system.FindByPersonId(id);
                if (b is null) Console.WriteLine("No se encontró una asignación para ese ID.");
                else Console.WriteLine($"{b.Person.FullName} (ID: {b.Person.Id}) tiene el asiento #{b.SeatNumber:00}, asignado {b.AssignedTime:yyyy-MM-dd HH:mm:ss}");
                break;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }

        Pause();
    }

    private static void RunBenchmark()
    {
        Console.WriteLine("BENCHMARK (Queue<T>)");
        Console.WriteLine("--------------------");
        Console.WriteLine("Este benchmark ejecuta Enqueue y Dequeue N veces usando Stopwatch.");
        Console.WriteLine("El resultado depende del equipo, sistema operativo y carga actual.");
        Console.WriteLine();

        int n = ReadInt("Ingrese N (ej. 1000000): ", defaultValue: 1000000, minValue: 1);

        // Enqueue
        var q = new Queue<int>(n);
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
            q.Enqueue(i);
        sw.Stop();
        long enqueueMs = sw.ElapsedMilliseconds;

        // Dequeue
        sw.Restart();
        for (int i = 0; i < n; i++)
            _ = q.Dequeue();
        sw.Stop();
        long dequeueMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Enqueue: {n:N0} operaciones -> {enqueueMs} ms");
        Console.WriteLine($"Dequeue: {n:N0} operaciones -> {dequeueMs} ms");
        Console.WriteLine($"Total:   {2L * n:N0} operaciones -> {enqueueMs + dequeueMs} ms");

        Pause();
    }

    private static int ReadInt(string prompt, int defaultValue, int minValue)
    {
        Console.Write(prompt);
        string? s = Console.ReadLine();

        if (!int.TryParse(s, out int value))
            value = defaultValue;

        if (value < minValue) value = minValue;

        return value;
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Presione ENTER para continuar...");
        Console.ReadLine();
    }
}
