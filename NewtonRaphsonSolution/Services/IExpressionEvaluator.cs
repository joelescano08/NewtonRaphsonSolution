namespace NewtonRaphsonSolution.Services
{
    public interface IExpressionEvaluator
    {
        double Evaluar(string expresion, double x);
        string DerivarSimbolicamente(string expresion);
    }
}
