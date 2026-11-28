namespace ExamenII.Operators
{
    public interface IOperador
    {
        string Simbolo {get;}
        string Nombre {get;}

        decimal Aplicar(decimal izquierda, decimal derecha);
        string ObtenerDescripcion();

    }
}
