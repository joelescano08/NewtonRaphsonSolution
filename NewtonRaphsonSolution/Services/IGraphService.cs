using OxyPlot;
using NewtonRaphsonSolution.Models;

namespace NewtonRaphsonSolution.Services
{
    public interface IGraphService
    {
        PlotModel Model { get; }
        void InitializePlot();
        void PlotFunction(string expresion, double minX, double maxX);
        void PlotIteration(NewtonIteration iteration, string expresion, bool showConstruction);
        void Clear();
        void ResetZoom();
    }
}
