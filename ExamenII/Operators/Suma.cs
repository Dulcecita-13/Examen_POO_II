namespace ExamenII.Operators
{
    public class Suma : OperadorBase
    {
        public override string Simbolo => "+";

        public override string Nombre => "Suma";

        public override decimal Aplicar(decimal izquierda, decimal derecha)
        {
            return izquierda + derecha;
        }
    }
}