using NewtonRaphsonSolution.Models;
using System;
using System.Diagnostics;

namespace NewtonRaphsonSolution.Services
{
    public class NewtonRaphsonService : INewtonRaphsonService
    {
        private readonly IExpressionEvaluator _evaluator;
        private readonly IDerivativeService _derivativeService;

        public NewtonRaphsonService(IExpressionEvaluator evaluator, IDerivativeService derivativeService)
        {
            _evaluator = evaluator;
            _derivativeService = derivativeService;
        }

        public double? BuscarValorInicial(string expresion, double intervaloMin, double intervaloMax)
        {
            try
            {
                // Dividimos el intervalo en 200 segmentos para buscar un cambio de signo (Raíz)
                int pasos = 200;
                double step = (intervaloMax - intervaloMin) / pasos;
                double xActual = intervaloMin;
                double? fActual = null;

                for (int i = 0; i <= pasos; i++)
                {
                    double fNuevo = _evaluator.Evaluar(expresion, xActual);
                    
                    if (!double.IsNaN(fNuevo) && !double.IsInfinity(fNuevo))
                    {
                        if (fActual.HasValue && Math.Sign(fActual.Value) != Math.Sign(fNuevo))
                        {
                            // Hubo un cambio de signo, el punto medio de este paso es un buen inicio
                            return xActual - (step / 2);
                        }
                        fActual = fNuevo;
                    }
                    
                    xActual += step;
                }
                return null; // No se encontró cambio de signo
            }
            catch
            {
                return null;
            }
        }

        public ResultadoNewton Calcular(string expresion, double x0, double tolerancia, int maxIteraciones)
        {
            var resultado = new ResultadoNewton();
            var sw = Stopwatch.StartNew();

            try
            {
                // Validación inicial de la función
                double fInicial = _evaluator.Evaluar(expresion, x0);
                if (double.IsNaN(fInicial) || double.IsInfinity(fInicial))
                {
                    return GenerarError(resultado, "La función no se puede evaluar en el valor inicial dado.");
                }

                // Intentar obtener la derivada simbólica una sola vez
                string derivadaSimbolica = _derivativeService.ObtenerDerivadaSimbolica(expresion);

                double xn = x0;
                double error = double.MaxValue;
                string metodoDerivacionUsado = "";

                for (int i = 1; i <= maxIteraciones; i++)
                {
                    var swParcial = Stopwatch.StartNew();
                    double fxn = _evaluator.Evaluar(expresion, xn);
                    
                    if (double.IsNaN(fxn) || double.IsInfinity(fxn))
                    {
                         return GenerarError(resultado, $"La función devolvió un valor inválido en la iteración {i}.");
                    }

                    double fpxn = _derivativeService.EvaluarDerivada(expresion, derivadaSimbolica, xn, out string metodo);
                    metodoDerivacionUsado = metodo;

                    // Validar derivada cero o extremadamente pequeña (evitar división por cero)
                    if (Math.Abs(fpxn) < 1e-15)
                    {
                        return GenerarError(resultado, $"La derivada se hizo cero (o casi cero) en la iteración {i}. El método no puede continuar.");
                    }

                    double correccion = fxn / fpxn;
                    double xnMas1 = xn - correccion;
                    
                    if (double.IsNaN(xnMas1) || double.IsInfinity(xnMas1))
                    {
                        return GenerarError(resultado, $"El cálculo de la nueva aproximación falló (NaN/Infinito) en la iteración {i}.");
                    }

                    error = Math.Abs(xnMas1 - xn);
                    swParcial.Stop();

                    var iteracion = new NewtonIteration
                    {
                        Numero = i,
                        Xn = xn,
                        FXn = fxn,
                        FPrimaXn = fpxn,
                        Correccion = correccion,
                        XnMas1 = xnMas1,
                        Error = error,
                        TiempoParcialMs = swParcial.Elapsed.TotalMilliseconds
                    };
                    resultado.IteracionesLista.Add(iteracion);

                    if (error <= tolerancia)
                    {
                        sw.Stop();
                        resultado.Raiz = xnMas1;
                        resultado.Convergio = true;
                        resultado.Iteraciones = i;
                        resultado.ErrorFinal = error;
                        resultado.MetodoDerivacion = metodoDerivacionUsado;
                        resultado.Mensaje = "El método convergió exitosamente.";
                        resultado.TiempoMs = sw.Elapsed.TotalMilliseconds;
                        return resultado;
                    }

                    xn = xnMas1;
                }

                sw.Stop();
                resultado.Convergio = false;
                resultado.Iteraciones = maxIteraciones;
                resultado.ErrorFinal = error;
                resultado.MetodoDerivacion = metodoDerivacionUsado;
                resultado.Mensaje = $"Se alcanzó el máximo de iteraciones ({maxIteraciones}) sin converger a la tolerancia deseada.";
                resultado.TiempoMs = sw.Elapsed.TotalMilliseconds;
                return resultado;
            }
            catch (Exception ex)
            {
                return GenerarError(resultado, $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        private ResultadoNewton GenerarError(ResultadoNewton resultado, string mensaje)
        {
            resultado.Convergio = false;
            resultado.Mensaje = mensaje;
            return resultado;
        }
    }
}
