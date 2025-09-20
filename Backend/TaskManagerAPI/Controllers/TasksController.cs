using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskDbContext _context;
        private readonly ILogger<TasksController> _logger;

        public TasksController(TaskDbContext context, ILogger<TasksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene una lista paginada de tareas con filtros opcionales
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PaginatedTasksDto>> GetTasks([FromQuery] TaskQueryDto query)
        {
            try
            {
                var queryable = _context.Tasks.AsQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(query.Estado))
                {
                    queryable = queryable.Where(t => t.Estado == query.Estado);
                }

                if (!string.IsNullOrEmpty(query.Prioridad))
                {
                    queryable = queryable.Where(t => t.Prioridad == query.Prioridad);
                }

                if (!string.IsNullOrEmpty(query.Search))
                {
                    var searchTerm = query.Search.ToLower();
                    queryable = queryable.Where(t => 
                        t.Titulo.ToLower().Contains(searchTerm) || 
                        t.Descripcion.ToLower().Contains(searchTerm));
                }

                // Calcular paginación
                var totalItems = await queryable.CountAsync();
                var totalPages = Math.Max((int)Math.Ceiling((double)totalItems / query.PerPage), 1);
                var currentPage = Math.Min(Math.Max(1, query.Page), totalPages);

                // Obtener tareas para la página actual
                var tasks = await queryable
                    .OrderByDescending(t => t.FechaCreacion)
                    .Skip((currentPage - 1) * query.PerPage)
                    .Take(query.PerPage)
                    .Select(t => new TaskDto
                    {
                        Id = t.Id,
                        Titulo = t.Titulo,
                        Descripcion = t.Descripcion,
                        Estado = t.Estado,
                        Prioridad = t.Prioridad,
                        FechaCreacion = t.FechaCreacion,
                        FechaVencimiento = t.FechaVencimiento
                    })
                    .ToListAsync();

                var result = new PaginatedTasksDto
                {
                    Items = tasks,
                    Pagination = new PaginationDto
                    {
                        TotalItems = totalItems,
                        TotalPages = totalPages,
                        CurrentPage = currentPage,
                        PerPage = query.PerPage,
                        HasNext = currentPage < totalPages,
                        HasPrev = currentPage > 1
                    }
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las tareas");
                return StatusCode(500, new { error = "Error interno del servidor", message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene una tarea específica por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "ID inválido", message = "El ID debe ser un número positivo" });
                }

                var task = await _context.Tasks.FindAsync(id);

                if (task == null)
                {
                    return NotFound(new { error = "Tarea no encontrada", message = $"No se encontró la tarea con ID {id}" });
                }

                var taskDto = new TaskDto
                {
                    Id = task.Id,
                    Titulo = task.Titulo,
                    Descripcion = task.Descripcion,
                    Estado = task.Estado,
                    Prioridad = task.Prioridad,
                    FechaCreacion = task.FechaCreacion,
                    FechaVencimiento = task.FechaVencimiento
                };

                return Ok(taskDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la tarea con ID {TaskId}", id);
                return StatusCode(500, new { error = "Error interno del servidor", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea una nueva tarea
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskDto createTaskDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar fecha de vencimiento
                if (createTaskDto.FechaVencimiento.HasValue && createTaskDto.FechaVencimiento < DateTime.Now)
                {
                    return BadRequest(new { error = "Fecha inválida", message = "La fecha de vencimiento debe ser futura" });
                }

                var task = new TaskModel
                {
                    Titulo = createTaskDto.Titulo.Trim(),
                    Descripcion = createTaskDto.Descripcion.Trim(),
                    Estado = createTaskDto.Estado,
                    Prioridad = createTaskDto.Prioridad,
                    FechaCreacion = DateTime.Now,
                    FechaVencimiento = createTaskDto.FechaVencimiento
                };

                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();

                var taskDto = new TaskDto
                {
                    Id = task.Id,
                    Titulo = task.Titulo,
                    Descripcion = task.Descripcion,
                    Estado = task.Estado,
                    Prioridad = task.Prioridad,
                    FechaCreacion = task.FechaCreacion,
                    FechaVencimiento = task.FechaVencimiento
                };

                return CreatedAtAction(nameof(GetTask), new { id = task.Id }, taskDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la tarea");
                return StatusCode(500, new { error = "Error interno del servidor", message = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza una tarea existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> UpdateTask(int id, UpdateTaskDto updateTaskDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "ID inválido", message = "El ID debe ser un número positivo" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    return NotFound(new { error = "Tarea no encontrada", message = $"No se encontró la tarea con ID {id}" });
                }

                // Validar que al menos un campo se esté actualizando
                var hasChanges = !string.IsNullOrEmpty(updateTaskDto.Titulo) ||
                                !string.IsNullOrEmpty(updateTaskDto.Descripcion) ||
                                !string.IsNullOrEmpty(updateTaskDto.Estado) ||
                                !string.IsNullOrEmpty(updateTaskDto.Prioridad) ||
                                updateTaskDto.FechaVencimiento != null;

                if (!hasChanges)
                {
                    return BadRequest(new { error = "Sin cambios", message = "Debe proporcionar al menos un campo para actualizar" });
                }

                // Validar fecha de vencimiento
                if (updateTaskDto.FechaVencimiento.HasValue && updateTaskDto.FechaVencimiento < DateTime.Now)
                {
                    return BadRequest(new { error = "Fecha inválida", message = "La fecha de vencimiento debe ser futura" });
                }

                // Actualizar campos
                if (!string.IsNullOrEmpty(updateTaskDto.Titulo))
                    task.Titulo = updateTaskDto.Titulo.Trim();

                if (!string.IsNullOrEmpty(updateTaskDto.Descripcion))
                    task.Descripcion = updateTaskDto.Descripcion.Trim();

                if (!string.IsNullOrEmpty(updateTaskDto.Estado))
                    task.Estado = updateTaskDto.Estado;

                if (!string.IsNullOrEmpty(updateTaskDto.Prioridad))
                    task.Prioridad = updateTaskDto.Prioridad;

                if (updateTaskDto.FechaVencimiento != null)
                    task.FechaVencimiento = updateTaskDto.FechaVencimiento;

                await _context.SaveChangesAsync();

                var taskDto = new TaskDto
                {
                    Id = task.Id,
                    Titulo = task.Titulo,
                    Descripcion = task.Descripcion,
                    Estado = task.Estado,
                    Prioridad = task.Prioridad,
                    FechaCreacion = task.FechaCreacion,
                    FechaVencimiento = task.FechaVencimiento
                };

                return Ok(taskDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la tarea con ID {TaskId}", id);
                return StatusCode(500, new { error = "Error interno del servidor", message = ex.Message });
            }
        }

        /// <summary>
        /// Elimina una tarea
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "ID inválido", message = "El ID debe ser un número positivo" });
                }

                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    return NotFound(new { error = "Tarea no encontrada", message = $"No se encontró la tarea con ID {id}" });
                }

                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();

                return Ok(new 
                { 
                    message = "Tarea eliminada exitosamente", 
                    id = id, 
                    titulo = task.Titulo 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la tarea con ID {TaskId}", id);
                return StatusCode(500, new { error = "Error interno del servidor", message = ex.Message });
            }
        }
    }
}