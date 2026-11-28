namespace ExamenII.Operators
{
    public class Potencia : OperadorBase
    {
        public override string Simbolo => "^";
        public override string Nombre => "Potencia";

        public override decimal Aplicar(decimal izquierda, decimal derecha)
        {
            return (decimal)Math.Pow((double)izquierda, (double)derecha);
        }
    }
}