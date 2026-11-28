using System.Globalization;
using ExamenII.Dtos;
using ExamenII.Operators;

namespace ExamenII.Services
{
    public class RpnService : IRpnService
    {
        private readonly IEnumerable<OperadorBase> _operadores;

        public RpnService(IEnumerable<OperadorBase> operadores)
        {
            _operadores = operadores;
        }

        public ResultadoRpnDto Evaluar(string expresion)
        {
            var resultado = new ResultadoRpnDto();
            var pila = new Stack<decimal>();
            var pasos = new List<PasoDto>();
            var tokens = expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i=0;i<tokens.Length;i++)
            {
                var token = tokens[i];
                if (decimal.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal numero))
                    {
                        pila.Push(numero);
                        pasos.Add(new PasoDto
                            {
                                Orden=i+1,
                                Token=token,
                                EstadoPila = string.Join(", ", pila.Reverse())
                            });
                    }
                else
                    {
                        var operador = _operadores.FirstOrDefault(op => op.Simbolo == token);
                        if (operador == null)
                        {
                            resultado.EsValida=false;
                            resultado.Error=$"Operador desconocido: {token}";
                            return resultado;
                        }

                        if (pila.Count<2)
                        {
                            resultado.EsValida = false;
                            resultado.Error = "Expresión inválida: no hay suficientes operandos.";
                            return resultado;
                        }

                        var derecha = pila.Pop();
                        var izquierda = pila.Pop();
                        var res = operador.Aplicar(izquierda, derecha);
                        pila.Push(res);

                        pasos.Add(new PasoDto
                        {
                            Orden = i + 1,
                            Token = token,
                            EstadoPila = string.Join(", ", pila.Reverse())
                        });
                    }
            }

            if (pila.Count!=1)
            {
                resultado.EsValida = false;
                resultado.Error = "Expresión inválida: quedan múltiples valores en la pila.";
                return resultado;
            }

            resultado.EsValida = true;
            resultado.Resultado = pila.Pop();
            resultado.Pasos = pasos;

            return resultado;
        }

        public IEnumerable<OperadorBase> ObtenerOperadores()
        {
            return _operadores;
        }
    }
}