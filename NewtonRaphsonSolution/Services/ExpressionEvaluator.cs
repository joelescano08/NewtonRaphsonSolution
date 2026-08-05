using AngouriMath;
using System;

namespace NewtonRaphsonSolution.Services
{
    public class ExpressionEvaluator : IExpressionEvaluator
    {
        public double Evaluar(string expresion, double x)
        {
            try
            {
                Entity expr = expresion;
                var result = expr.Substitute("x", x).EvalNumerical();
                return (double)result;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al evaluar la expresión: {ex.Message}");
            }
        }

        public string DerivarSimbolicamente(string expresion)
        {
            try
            {
                Entity expr = expresion;
                var derivative = expr.Differentiate("x").Simplify();
                return derivative.ToString();
            }
            catch
            {
                return null;
            }
        }
    }
}
