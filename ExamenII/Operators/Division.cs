namespace ExamenII.Operators
{
    public class Division : OperadorBase
    {
        public override string Simbolo =>"/";
        public override string Nombre => "División";

        public override decimal Aplicar(decimal izquierda, decimal derecha)
        {
            if (derecha == 0)
            {
                throw new DivideByZeroException("La división entre cero no está definida.");
            }
            return izquierda / derecha;
        }
    }
}