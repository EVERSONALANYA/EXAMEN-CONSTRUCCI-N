using System;

namespace MediReserve.Domain.Entities;

public class Cita
{
    public int Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; } = default!;
    public string Estado { get; set; } = "Pendiente"; // Pendiente, Confirmada, Cancelada, etc.

    // Claves Foráneas y Relaciones
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = default!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = default!;
}