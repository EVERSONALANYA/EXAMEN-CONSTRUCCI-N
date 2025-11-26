using System.Collections.Generic;

namespace MediReserve.Domain.Entities;

public class Doctor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string Apellido { get; set; } = default!;
    public string Licencia { get; set; } = default!;
    public string Telefono { get; set; } = default!;

    // Clave Foránea
    public int EspecialidadId { get; set; }
    public Especialidad Especialidad { get; set; } = default!;

    // Relación de navegación (un doctor puede tener muchas citas)
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    public bool Activo { get; set; } = true;
}
