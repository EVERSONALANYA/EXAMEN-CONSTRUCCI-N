using System.Collections.Generic;

namespace MediReserve.Domain.Entities;

public class Paciente
{
    public int Id { get; set; }
    public string Documento { get; set; } = default!;
    public string Nombre { get; set; } = default!;
    public string Apellido { get; set; } = default!;
    public string Telefono { get; set; } = default!;
    public string Email { get; set; } = default!;

    // Relación de navegación (un paciente puede tener muchas citas)
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    public bool Activo { get; set; } = true;
}