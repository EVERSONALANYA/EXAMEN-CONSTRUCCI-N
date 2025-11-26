using MediReserve.Domain.Contracts;
using MediReserve.Domain.Entities;
using MediReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore; 
using System.Threading.Tasks;
using System;

 
namespace MediReserve.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MediReserveDbContext _ctx;

    // Inicializa los repositorios específicos
    public UnitOfWork(MediReserveDbContext ctx)
    {
        _ctx = ctx;
        // Se utiliza el GenericRepository para implementar cada propiedad de la interfaz IUnitOfWork
        Especialidades = new GenericRepository<Especialidad>(_ctx);
        Doctores = new GenericRepository<Doctor>(_ctx);
        Pacientes = new GenericRepository<Paciente>(_ctx);
        Citas = new GenericRepository<Cita>(_ctx);
    }

    // Propiedades de la interfaz IUnitOfWork
    public IGenericRepository<Especialidad> Especialidades { get; }
    public IGenericRepository<Doctor> Doctores { get; }
    public IGenericRepository<Paciente> Pacientes { get; }
    public IGenericRepository<Cita> Citas { get; }

    // Implementa la función central: guardar todos los cambios
    public Task<int> CommitAsync() => _ctx.SaveChangesAsync();

    // Implementa la función de descarte de recursos asíncrona (importante para DbContext)
    public ValueTask DisposeAsync() => _ctx.DisposeAsync();
}

