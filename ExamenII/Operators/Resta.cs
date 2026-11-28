namespace ExamenII.Operators
{
    public class Resta : OperadorBase
    {
        public override string Simbolo => "-";
        public override string Nombre => "Resta";

        public override decimal Aplicar(decimal izquierda, decimal derecha)
        {
            return izquierda - derecha;
        }
    }


}