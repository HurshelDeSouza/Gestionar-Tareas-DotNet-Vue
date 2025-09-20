using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Models
{
    public class TaskModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public string Estado { get; set; } = "pendiente"; // pendiente, en_progreso, completada

        [Required]
        public string Prioridad { get; set; } = "baja"; // baja, media, alta

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaVencimiento { get; set; }
    }
}