using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<TaskModel> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Task
            modelBuilder.Entity<TaskModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                entity.Property(e => e.Titulo)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Descripcion)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasDefaultValue("pendiente");

                entity.Property(e => e.Prioridad)
                    .IsRequired()
                    .HasDefaultValue("baja");

                entity.Property(e => e.FechaCreacion)
                    .IsRequired()
                    .HasDefaultValueSql("datetime('now')");

                entity.Property(e => e.FechaVencimiento)
                    .IsRequired(false);

                // Índices para mejorar el rendimiento de las consultas
                entity.HasIndex(e => e.Estado);
                entity.HasIndex(e => e.Prioridad);
                entity.HasIndex(e => e.FechaCreacion);
            });

            // Datos de prueba
            modelBuilder.Entity<TaskModel>().HasData(
                new TaskModel
                {
                    Id = 1,
                    Titulo = "Tarea de ejemplo",
                    Descripcion = "Esta es una tarea de ejemplo para probar la aplicación",
                    Estado = "pendiente",
                    Prioridad = "media",
                    FechaCreacion = DateTime.Now,
                    FechaVencimiento = DateTime.Now.AddDays(7)
                },
                new TaskModel
                {
                    Id = 2,
                    Titulo = "Revisar código",
                    Descripcion = "Revisar el código del proyecto antes del deployment",
                    Estado = "en_progreso",
                    Prioridad = "alta",
                    FechaCreacion = DateTime.Now.AddDays(-1),
                    FechaVencimiento = DateTime.Now.AddDays(2)
                },
                new TaskModel
                {
                    Id = 3,
                    Titulo = "Documentar API",
                    Descripcion = "Crear documentación completa de la API REST",
                    Estado = "completada",
                    Prioridad = "baja",
                    FechaCreacion = DateTime.Now.AddDays(-3),
                    FechaVencimiento = null
                }
            );
        }
    }
}