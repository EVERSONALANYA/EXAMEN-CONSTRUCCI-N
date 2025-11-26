using System.Collections.Generic;
using System.Numerics;

namespace MediReserve.Domain.Entities;

public class Especialidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string Descripcion { get; set; } = default!;

    // Relación de navegación (una especialidad puede tener varios doctores)
    public ICollection<Doctor> Doctores { get; set; } = new List<Doctor>();
}
