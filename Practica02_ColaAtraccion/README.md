# Practica 02 - Estructura de Datos (UEA)
## Sistema: Asignación de 30 asientos en orden de llegada (Cola FIFO)

### Requisitos
- .NET SDK 8.0 (o superior).  
  Si usas .NET 6/7, cambia el `TargetFramework` en el archivo `.csproj`.

### Ejecución (consola)
```bash
dotnet restore
dotnet run
```

### Descripción rápida
- Se usa `Queue<Person>` para simular la cola de espera (FIFO).
- Al asignar un asiento se hace `Dequeue()` al primer elemento.
- Los asientos asignados se almacenan en un arreglo de tamaño fijo (capacidad = 30) para poder consultar por número de asiento.

### Estructura del proyecto
- `Program.cs`: Menú y flujo principal.
- `Models/Person.cs`: Entidad Persona.
- `Models/SeatAssignment.cs`: Registro de asignación de asiento.
- `Services/AttractionQueueSystem.cs`: Lógica del sistema (cola + asientos).
