using System;
using System.ComponentModel.DataAnnotations; // Para validaciones

namespace TaskManager.Domain.Entities
{
    public class Task // Entidad principal (Single Responsibility: solo datos)
    {
        [Key] // Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es requerido")] // Validación
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
