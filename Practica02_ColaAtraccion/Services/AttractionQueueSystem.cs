using System.Collections.Generic;
using System.Linq;

using Practica02_ColaAtraccion.Models;

namespace Practica02_ColaAtraccion.Services;

/// <summary>
/// Sistema para asignar asientos en orden de llegada (FIFO) usando una cola.
/// </summary>
public class AttractionQueueSystem
{
    private readonly int _capacity;
    private readonly Queue<Person> _queue;
    private readonly SeatAssignment?[] _seats; // índice 0..capacity-1
    private int _sold;

    public AttractionQueueSystem(int capacity = 30)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity), "La capacidad debe ser mayor que cero.");

        _capacity = capacity;
        _queue = new Queue<Person>();
        _seats = new SeatAssignment?[capacity];
        _sold = 0;
    }

    public int Capacity => _capacity;
    public int SoldCount => _sold;
    public int AvailableCount => _capacity - _sold;
    public int WaitingCount => _queue.Count;
    public bool IsSoldOut => _sold >= _capacity;

    /// <summary>
    /// Registra una persona en la cola de espera.
    /// </summary>
    public void Enqueue(Person person)
    {
        if (IsSoldOut)
            throw new InvalidOperationException("No se puede registrar más personas: todos los asientos ya fueron asignados.");

        _queue.Enqueue(person);
    }

    /// <summary>
    /// Asigna el siguiente asiento a la primera persona en la cola.
    /// </summary>
    public SeatAssignment SellNextSeat()
    {
        if (IsSoldOut)
            throw new InvalidOperationException("Todos los asientos ya fueron asignados.");

        if (_queue.Count == 0)
            throw new InvalidOperationException("No hay personas en la cola.");

        var next = _queue.Dequeue();
        int seatNumber = _sold + 1;

        var assignment = new SeatAssignment(seatNumber, next, DateTime.Now);
        _seats[seatNumber - 1] = assignment;
        _sold++;

        return assignment;
    }

    /// <summary>
    /// Devuelve una copia (snapshot) de la cola para reportes sin exponer el estado interno.
    /// </summary>
    public IReadOnlyList<Person> GetWaitingQueueSnapshot()
        => _queue.ToList();

    /// <summary>
    /// Devuelve todas las asignaciones realizadas.
    /// </summary>
    public IReadOnlyList<SeatAssignment> GetSoldSeats()
        => _seats.Where(a => a is not null).Select(a => a!).ToList();

    public SeatAssignment? FindBySeatNumber(int seatNumber)
    {
        if (seatNumber < 1 || seatNumber > _capacity) return null;
        return _seats[seatNumber - 1];
    }

    public SeatAssignment? FindByPersonId(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        id = id.Trim();

        return GetSoldSeats().FirstOrDefault(a => a.Person.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }
}
