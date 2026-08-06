using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using NewtonRaphsonSolution.Models;
using System;
using System.Linq;

namespace NewtonRaphsonSolution.Services
{
    public class GraphService : IGraphService
    {
        private readonly IExpressionEvaluator _evaluator;
        public PlotModel Model { get; private set; }

        public GraphService(IExpressionEvaluator evaluator)
        {
            _evaluator = evaluator;
            Model = new PlotModel();
            InitializePlot();
        }

        public void InitializePlot()
        {
            Model.Title = "";
            Model.Background = OxyColors.White;
            Model.IsLegendVisible = true;
            Model.LegendPosition = LegendPosition.TopRight;
            Model.LegendBackground = OxyColor.FromAColor(200, OxyColors.White);
            Model.LegendBorder = OxyColors.LightGray;

            // Eje X
            var xAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "x",
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineColor = OxyColors.WhiteSmoke,
                PositionAtZeroCrossing = true,
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColors.Black
            };
            
            // Eje Y
            var yAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "f(x)",
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineColor = OxyColors.WhiteSmoke,
                PositionAtZeroCrossing = true,
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColors.Black
            };

            Model.Axes.Clear();
            Model.Axes.Add(xAxis);
            Model.Axes.Add(yAxis);
            Model.Series.Clear();
            Model.Annotations.Clear();
        }

        public void Clear()
        {
            Model.Series.Clear();
            Model.Annotations.Clear();
            Model.InvalidatePlot(true);
        }

        public void ResetZoom()
        {
            Model.ResetAllAxes();
            Model.InvalidatePlot(false);
        }

        public void PlotFunction(string expresion, double minX, double maxX)
        {
            Clear();
            if (minX >= maxX) return;

            var functionSeries = new LineSeries
            {
                Title = "f(x)",
                Color = OxyColor.Parse("#1D52B3"),
                StrokeThickness = 2,
                LineJoin = LineJoin.Round
            };

            // Generar puntos para que la curva sea suave
            int pointCount = 1000;
            double step = (maxX - minX) / pointCount;
            
            for (int i = 0; i <= pointCount; i++)
            {
                double x = minX + (i * step);
                try
                {
                    double y = _evaluator.Evaluar(expresion, x);
                    if (!double.IsNaN(y) && !double.IsInfinity(y))
                    {
                        functionSeries.Points.Add(new DataPoint(x, y));
                    }
                }
                catch { }
            }

            Model.Series.Add(functionSeries);
            Model.InvalidatePlot(true);
        }

        public void PlotIteration(NewtonIteration iteration, string expresion, bool showConstruction)
        {
            // Remover series de iteraciones anteriores (mantener solo la función en índice 0)
            while (Model.Series.Count > 1) 
            {
                Model.Series.RemoveAt(1);
            }
            Model.Annotations.Clear();

            // Tangente
            var tangentSeries = new LineSeries
            {
                Title = "Tangente",
                Color = OxyColor.Parse("#B37F1D"),
                StrokeThickness = 2,
                LineStyle = LineStyle.Dash
            };

            // Calcular puntos de la tangente: y - f(xn) = f'(xn) * (x - xn)
            double delta = Math.Abs(iteration.XnMas1 - iteration.Xn) * 1.5;
            if (delta < 1) delta = 2; // margen por defecto
            
            double x1 = Math.Min(iteration.Xn, iteration.XnMas1) - delta;
            double x2 = Math.Max(iteration.Xn, iteration.XnMas1) + delta;

            double y1 = iteration.FPrimaXn * (x1 - iteration.Xn) + iteration.FXn;
            double y2 = iteration.FPrimaXn * (x2 - iteration.Xn) + iteration.FXn;
            
            tangentSeries.Points.Add(new DataPoint(x1, y1));
            tangentSeries.Points.Add(new DataPoint(x2, y2));
            Model.Series.Add(tangentSeries);

            // Punto actual (Xn, f(Xn))
            var pointSeries = new ScatterSeries
            {
                Title = "Punto actual",
                MarkerType = MarkerType.Circle,
                MarkerSize = 5,
                MarkerFill = OxyColor.Parse("#B31D51")
            };
            pointSeries.Points.Add(new ScatterPoint(iteration.Xn, iteration.FXn));
            Model.Series.Add(pointSeries);

            // Intersección con el eje X (Xn+1, 0)
            var nextPointSeries = new ScatterSeries
            {
                Title = "Nueva aprox.",
                MarkerType = MarkerType.Circle,
                MarkerSize = 5,
                MarkerFill = OxyColor.Parse("#1DB37E")
            };
            nextPointSeries.Points.Add(new ScatterPoint(iteration.XnMas1, 0));
            Model.Series.Add(nextPointSeries);

            // Construcción Geométrica
            if (showConstruction)
            {
                // Línea vertical desde el eje X hasta la curva en Xn
                var constructLine1 = new LineSeries
                {
                    Color = OxyColor.FromAColor(150, OxyColors.Gray),
                    LineStyle = LineStyle.Dash,
                    StrokeThickness = 1,
                    RenderInLegend = false
                };
                constructLine1.Points.Add(new DataPoint(iteration.Xn, 0));
                constructLine1.Points.Add(new DataPoint(iteration.Xn, iteration.FXn));
                Model.Series.Add(constructLine1);

                // Línea vertical en la nueva aproximación para indicar el próximo salto
                var constructLine2 = new LineSeries
                {
                    Color = OxyColor.FromAColor(150, OxyColors.Gray),
                    LineStyle = LineStyle.Dash,
                    StrokeThickness = 1,
                    RenderInLegend = false
                };
                constructLine2.Points.Add(new DataPoint(iteration.XnMas1, 0));
                
                try
                {
                    double fNext = _evaluator.Evaluar(expresion, iteration.XnMas1);
                    if (!double.IsNaN(fNext) && !double.IsInfinity(fNext))
                    {
                        constructLine2.Points.Add(new DataPoint(iteration.XnMas1, fNext));
                    }
                }
                catch { }

                Model.Series.Add(constructLine2);
            }

            Model.InvalidatePlot(false);
        }
    }
}
