namespace Practica02_ColaAtraccion.Models;

public class Person
{
    public string Id { get; }
    public string FullName { get; }
    public DateTime ArrivalTime { get; }

    public Person(string id, string fullName, DateTime? arrivalTime = null)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El ID no puede ser vacío.", nameof(id));
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("El nombre no puede ser vacío.", nameof(fullName));

        Id = id.Trim();
        FullName = fullName.Trim();
        ArrivalTime = arrivalTime ?? DateTime.Now;
    }

    public override string ToString()
        => $"{FullName} (ID: {Id}, Llegada: {ArrivalTime:yyyy-MM-dd HH:mm:ss})";
}
