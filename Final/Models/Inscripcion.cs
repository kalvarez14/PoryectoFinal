using System.ComponentModel.DataAnnotations;
using System;

namespace Final.Models
{
    public class Inscripcion
    {
        [Key]
        public int IdInscripcion { get; set; }

        [Required]
        public int IdEstudiante { get; set; }
        public Estudiante? Estudiante { get; set; }

        [Required]
        public int IdMateria { get; set; }
        public Materia? Materia { get; set; }

        [Required]
        [StringLength(20)]
        public string Periodo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaInscripcion { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = string.Empty;

        // Nueva propiedad para calificación, opcional
        public decimal? Calificacion { get; set; }
    }
}
