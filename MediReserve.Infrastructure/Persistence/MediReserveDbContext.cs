using MediReserve.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MediReserve.Infrastructure.Persistence;

public class MediReserveDbContext : DbContext
{
    // Constructor (necesario para la Inyección de Dependencias)
    public MediReserveDbContext(DbContextOptions<MediReserveDbContext> options) : base(options) { }

    // DbSets (mapean las entidades a tablas)
    public DbSet<Doctor> Doctores => Set<Doctor>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Especialidad> Especialidades => Set<Especialidad>();
    public DbSet<Cita> Citas => Set<Cita>();

    // Configuración de restricciones y precisión (Fluent API)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración para Doctor
        modelBuilder.Entity<Doctor>(e =>
        {
            e.Property(d => d.Nombre).HasMaxLength(100).IsRequired();
            e.Property(d => d.Apellido).HasMaxLength(100).IsRequired();
            e.Property(d => d.Licencia).HasMaxLength(20).IsRequired();
            e.HasIndex(d => d.Licencia).IsUnique(); // Asegura que la licencia sea única
        });

        // Configuración para Paciente
        modelBuilder.Entity<Paciente>(e =>
        {
            e.Property(p => p.Documento).HasMaxLength(15).IsRequired();
            e.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
            e.Property(p => p.Apellido).HasMaxLength(100).IsRequired();
            e.HasIndex(p => p.Documento).IsUnique(); // Asegura que el documento sea único
        });

        // Configuración para Cita
        modelBuilder.Entity<Cita>(e =>
        {
            e.Property(c => c.Motivo).HasMaxLength(250);
            e.Property(c => c.Estado).HasMaxLength(30);
        });

        // Configuración para Especialidad
        modelBuilder.Entity<Especialidad>(e =>
        {
            e.Property(s => s.Nombre).HasMaxLength(100).IsRequired();
        });

        // Relación: Paciente tiene muchas Citas
        modelBuilder.Entity<Paciente>()
            .HasMany(p => p.Citas)
            .WithOne(c => c.Paciente)
            .HasForeignKey(c => c.PacienteId);

        // Relación: Doctor tiene muchas Citas
        modelBuilder.Entity<Doctor>()
            .HasMany(d => d.Citas)
            .WithOne(c => c.Doctor)
            .HasForeignKey(c => c.DoctorId);

        // Relación: Especialidad tiene muchos Doctores
        modelBuilder.Entity<Especialidad>()
            .HasMany(s => s.Doctores)
            .WithOne(d => d.Especialidad)
            .HasForeignKey(d => d.EspecialidadId);

        base.OnModelCreating(modelBuilder);
    }
}