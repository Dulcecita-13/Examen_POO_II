namespace ExamenII.Dtos
{
    public class ResultadoRpnDto
    {
        public bool EsValida {get; set;}
        public decimal? Resultado {get; set;}

        public string? Error{get; set;}
        public List<PasoDto> Pasos {get; set;} = [];

    }
}