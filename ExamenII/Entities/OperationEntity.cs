namespace ExamenII.Entities
{
    public class OperationEntity : BaseEntity
    {
        public string Expression {get;set;} = string.Empty;
        public decimal? Resultado {get;set;}
        public bool EsValida {get;set;}
        public string? MensajeError {get;set;}
        
        public ICollection<PasoEntity> Pasos {get;set;} = new List<PasoEntity>();
    }
}