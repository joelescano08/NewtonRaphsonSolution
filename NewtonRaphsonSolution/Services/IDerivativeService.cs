namespace NewtonRaphsonSolution.Services
{
    public interface IDerivativeService
    {
        string ObtenerDerivadaSimbolica(string expresion);
        double EvaluarDerivada(string expresion, string derivadaSimbolica, double x, out string metodoUtilizado);
    }
}
