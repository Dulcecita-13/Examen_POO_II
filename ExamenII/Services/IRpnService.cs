using ExamenII.Dtos;
using ExamenII.Operators;

namespace ExamenII.Services
{
    public interface IRpnService
    {
        ResultadoRpnDto Evaluar(string expresion);

        IEnumerable<OperadorBase> ObtenerOperadores();
    }
}
