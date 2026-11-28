namespace ExamenII.Operators
{
    public class Multiplicacion : OperadorBase
    {
        public override string Simbolo => "*";
        public override string Nombre => "Multiplicación";

        public override decimal Aplicar(decimal izquierda, decimal derecha)
        {
            return izquierda * derecha;
        }
    }
}