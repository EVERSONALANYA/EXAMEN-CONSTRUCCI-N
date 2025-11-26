using MediReserve.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace MediReserve.Domain.Contracts;

public interface IUnitOfWork : IAsyncDisposable
{
    IGenericRepository<Especialidad> Especialidades { get; }
    IGenericRepository<Doctor> Doctores { get; }
    IGenericRepository<Paciente> Pacientes { get; }
    IGenericRepository<Cita> Citas { get; }

    // Método clave para confirmar (guardar) todos los cambios de la transacción
    Task<int> CommitAsync();
}