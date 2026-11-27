using System.ComponentModel.DataAnnotations;
namespace RRHH.API.Dtos.Feedbacks
{
    public class FeedbackCreateDto
    {
         [Display(Name = "Empleado")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public Guid EmployeeId { get; set; }


        [Display(Name = "Tipo de retroalimentación")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public Guid FeedbackTypeId { get; set; }


        [Display(Name = "Título")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(70, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres", MinimumLength = 3)]
        public string? Title { get; set; }


        [Display(Name = "Comentario")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(250, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres", MinimumLength = 3)]
        public string? Comment { get; set; }


        [Display(Name = "Reporta")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public Guid GivenById { get; set; }
    }
}