using StepApp.Api.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace StepApp.Api.Helpers.Dtos.TasksDtos
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de tarea es obligatorio.")]
        [EnumDataType(typeof(TaskType), ErrorMessage = "Tipo de tarea no válido.")]
        public TaskType Type { get; set; }

        [Required(ErrorMessage = "La severidad es obligatoria.")]
        [EnumDataType(typeof(Severity), ErrorMessage = "Severidad no válida.")]
        public Severity Severity { get; set; }
    }
}
