using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Final.Models
{
    public class Materia
    {
        [Key]
        public int IdMateria { get; set; }

        [Display(Name = "Nombre de la materia")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(100)]
        public string NombreMateria { get; set; } = string.Empty;

        [Display(Name = "Semestre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(10)]
        public string Semestre { get; set; } = string.Empty;

        [Display(Name = "Profesor asignado")]
        [StringLength(100)]
        public string? ProfesorAsignado { get; set; }

        public ICollection<Inscripcion>? Inscripciones { get; set; }
    }
}
