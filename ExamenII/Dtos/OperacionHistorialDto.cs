namespace ExamenII.Dtos.Responses;

public class OperacionHistorialDto
{
    public string Expresion {get; set;}=string.Empty;
    public decimal Resultado { get; set; }
    public bool EsValida { get; set; }
    public string? MensajeError { get; set; }
    public DateTime FechaOperacion { get; set; }


}