using System.ComponentModel.DataAnnotations;

namespace proyWatchlist.Models
{
    public class Contenido
    {
        [Display(Name = "ID")]
        public int IdCont { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Selecciona un tipo")]
        [Display(Name = "Tipo")]
        public string IdTipo { get; set; }

        [Display(Name = "Tipo")]
        public string NombreTipo { get; set; }

        [Required(ErrorMessage = "Selecciona un estado")]
        [Display(Name = "Estado")]
        public string IdEstado { get; set; }

        [Display(Name = "Estado")]
        public string NombreEstado { get; set; }

        [Range(0, 10, ErrorMessage = "La calificación va de 0 a 10")]
        [Display(Name = "Calificación")]
        public int Calificacion { get; set; }

        [StringLength(255, ErrorMessage = "Máximo 255 caracteres")]
        public string Comentarios { get; set; }

        [Display(Name = "Foto")]
        public string Foto { get; set; }
    }
}