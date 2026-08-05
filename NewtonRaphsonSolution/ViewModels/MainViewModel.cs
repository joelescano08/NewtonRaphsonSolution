using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewtonRaphsonSolution.Models;
using NewtonRaphsonSolution.Services;
using System.Threading.Tasks;

namespace NewtonRaphsonSolution.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly INewtonRaphsonService _newtonRaphsonService;

        // Entradas
        [ObservableProperty]
        private string expresion = "x^3-x-2";

        [ObservableProperty]
        private double valorInicial = 1.0;

        [ObservableProperty]
        private double tolerancia = 1e-6;

        [ObservableProperty]
        private int maxIteraciones = 50;

        // Configuración Búsqueda Automática
        [ObservableProperty]
        private bool isBusquedaAutomatica;

        [ObservableProperty]
        private double intervaloMin = -100;

        [ObservableProperty]
        private double intervaloMax = 100;

        // Resultados
        [ObservableProperty]
        private ResultadoNewton? resultado;

        [ObservableProperty]
        private bool hasResultado;

        [ObservableProperty]
        private string mensajeGlobal = string.Empty;

        [ObservableProperty]
        private bool isBusy;

        public MainViewModel(INewtonRaphsonService newtonRaphsonService)
        {
            _newtonRaphsonService = newtonRaphsonService;
        }

        [RelayCommand]
        private async Task CalcularAsync()
        {
            if (string.IsNullOrWhiteSpace(Expresion))
            {
                MensajeGlobal = "Por favor, introduce una función matemática válida.";
                return;
            }

            IsBusy = true;
            HasResultado = false;
            MensajeGlobal = string.Empty;
            Resultado = null;

            // Pequeña pausa para permitir que la UI reaccione y muestre un indicador de carga si fuera necesario
            await Task.Delay(50);

            try
            {
                double x0 = ValorInicial;

                if (IsBusquedaAutomatica)
                {
                    double? x0Automatico = _newtonRaphsonService.BuscarValorInicial(Expresion, IntervaloMin, IntervaloMax);
                    
                    if (x0Automatico.HasValue)
                    {
                        x0 = x0Automatico.Value;
                        // Actualizamos el valor inicial visual para que el usuario vea qué número se eligió
                        ValorInicial = x0; 
                    }
                    else
                    {
                        MensajeGlobal = $"No se detectó un cambio de signo en el intervalo [{IntervaloMin}, {IntervaloMax}]. Es posible que no existan raíces o debas ampliar el intervalo.";
                        IsBusy = false;
                        return;
                    }
                }

                Resultado = _newtonRaphsonService.Calcular(Expresion, x0, Tolerancia, MaxIteraciones);
                HasResultado = true;
            }
            catch (System.Exception ex)
            {
                MensajeGlobal = $"Ocurrió un error general de ejecución: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
