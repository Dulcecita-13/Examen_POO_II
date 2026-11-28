using System.ComponentModel.DataAnnotations;

namespace ExamenII.Dtos.Request
{
    public class EvaluarRequestDto
    {
        [Required(ErrorMessage = "La expresión es obligatoria.")]
        [MaxLength(200)]
        public string Expresion { get; set; } = string.Empty;
    }
}