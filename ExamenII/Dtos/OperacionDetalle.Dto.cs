namespace ExamenII.Dtos.Responses;

public class OperacionDetalleDto
{
    public Guid Id { get; set; }
    public string Expresion { get; set; } = string.Empty;
    public decimal Resultado { get; set; }
    public bool EsValida { get; set; }
    public string? MensajeError { get; set; }
    public DateTime FechaOperacion { get; set; }

    public List<PasoDto> Pasos { get; set; } = [];
}