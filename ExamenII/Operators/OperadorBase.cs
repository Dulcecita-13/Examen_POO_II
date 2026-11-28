namespace ExamenII.Operators
{
   public abstract class OperadorBase : IOperador
    {
        public abstract string Simbolo {get;}
        public abstract string Nombre {get;}

        public abstract decimal Aplicar(decimal izquierda, decimal derecha);

        public virtual string ObtenerDescripcion()
        {
            return $"Operador {Nombre} ({Simbolo})";
        }
    }
}
