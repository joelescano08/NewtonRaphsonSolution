using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using OxyPlot.Maui.Skia;

namespace NewtonRaphsonSolution
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseOxyPlotSkia()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Register Services
            builder.Services.AddTransient<NewtonRaphsonSolution.Services.IExpressionEvaluator, NewtonRaphsonSolution.Services.ExpressionEvaluator>();
            builder.Services.AddTransient<NewtonRaphsonSolution.Services.IDerivativeService, NewtonRaphsonSolution.Services.DerivativeService>();
            builder.Services.AddTransient<NewtonRaphsonSolution.Services.INewtonRaphsonService, NewtonRaphsonSolution.Services.NewtonRaphsonService>();
            builder.Services.AddSingleton<NewtonRaphsonSolution.Services.IGraphService, NewtonRaphsonSolution.Services.GraphService>();

            // Register ViewModels and Views
            builder.Services.AddTransient<NewtonRaphsonSolution.ViewModels.MainViewModel>();
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}
