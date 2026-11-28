namespace ExamenII.Entities
{
    public class PasoEntity : BaseEntity
    {
        public int Orden {get; set;}
        public string Token {get; set;} = string.Empty;
        public string EstadoPila {get; set;}= string.Empty;
        public Guid OperationEntityId {get; set;}
        public OperationEntity Operation {get; set;} = null!;
    }
}