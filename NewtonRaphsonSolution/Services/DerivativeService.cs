namespace NewtonRaphsonSolution.Services
{
    public class DerivativeService : IDerivativeService
    {
        private readonly IExpressionEvaluator _evaluator;
        private const double H = 1e-6;

        public DerivativeService(IExpressionEvaluator evaluator)
        {
            _evaluator = evaluator;
        }

        public string ObtenerDerivadaSimbolica(string expresion)
        {
            return _evaluator.DerivarSimbolicamente(expresion);
        }

        public double EvaluarDerivada(string expresion, string derivadaSimbolica, double x, out string metodoUtilizado)
        {
            // Intentar con la derivada simbólica si fue posible obtenerla
            if (!string.IsNullOrWhiteSpace(derivadaSimbolica))
            {
                try
                {
                    double result = _evaluator.Evaluar(derivadaSimbolica, x);
                    if (!double.IsNaN(result) && !double.IsInfinity(result))
                    {
                        metodoUtilizado = "Simbólica";
                        return result;
                    }
                }
                catch
                {
                    // Fallback transparente a numérica
                }
            }

            // Fallback a derivada numérica (diferencia central)
            metodoUtilizado = "Numérica";
            return DerivadaNumerica(expresion, x);
        }

        private double DerivadaNumerica(string expresion, double x)
        {
            double fXPlusH = _evaluator.Evaluar(expresion, x + H);
            double fXMinusH = _evaluator.Evaluar(expresion, x - H);
            return (fXPlusH - fXMinusH) / (2 * H);
        }
    }
}
