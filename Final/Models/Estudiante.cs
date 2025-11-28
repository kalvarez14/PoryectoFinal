using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Final.Models
{
    public class Estudiante
    {
        [Key]
        public int IdEstudiante { get; set; }

        [Display(Name = "Nombre completo")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(120)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Display(Name = "Matrícula")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(15)]
        public string Matricula { get; set; } = string.Empty;

        [Display(Name = "Carrera")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(80)]
        public string Carrera { get; set; } = string.Empty;

        [Display(Name = "Correo")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "El correo debe tener un formato válido, por ejemplo usuario@dominio.com")]
        [RegularExpression(@"^[^@\s]+@ucol\.mx$", ErrorMessage = "El correo debe pertenecer al dominio '@ucol.mx'.")]
        public string Correo { get; set; } = string.Empty;

        public ICollection<Inscripcion>? Inscripciones { get; set; }
    }
}
