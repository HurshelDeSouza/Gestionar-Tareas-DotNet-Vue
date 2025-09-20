using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
    }

    public class CreateTaskDto
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede exceder 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [RegularExpression("^(pendiente|en_progreso|completada)$", ErrorMessage = "Estado inválido")]
        public string Estado { get; set; } = "pendiente";

        [Required(ErrorMessage = "La prioridad es obligatoria")]
        [RegularExpression("^(baja|media|alta)$", ErrorMessage = "Prioridad inválida")]
        public string Prioridad { get; set; } = "baja";

        public DateTime? FechaVencimiento { get; set; }
    }

    public class UpdateTaskDto
    {
        [StringLength(100, ErrorMessage = "El título no puede exceder 100 caracteres")]
        public string? Titulo { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? Descripcion { get; set; }

        [RegularExpression("^(pendiente|en_progreso|completada)$", ErrorMessage = "Estado inválido")]
        public string? Estado { get; set; }

        [RegularExpression("^(baja|media|alta)$", ErrorMessage = "Prioridad inválida")]
        public string? Prioridad { get; set; }

        public DateTime? FechaVencimiento { get; set; }
    }

    public class TaskQueryDto
    {
        public string? Estado { get; set; }
        public string? Prioridad { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PerPage { get; set; } = 5;
    }

    public class PaginatedTasksDto
    {
        public List<TaskDto> Items { get; set; } = new();
        public PaginationDto Pagination { get; set; } = new();
    }

    public class PaginationDto
    {
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PerPage { get; set; }
        public bool HasNext { get; set; }
        public bool HasPrev { get; set; }
    }
}