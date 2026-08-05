using NewtonRaphsonSolution.Models;

namespace NewtonRaphsonSolution.Services
{
    public interface INewtonRaphsonService
    {
        ResultadoNewton Calcular(string expresion, double x0, double tolerancia, int maxIteraciones);
        double? BuscarValorInicial(string expresion, double intervaloMin, double intervaloMax);
    }
}
