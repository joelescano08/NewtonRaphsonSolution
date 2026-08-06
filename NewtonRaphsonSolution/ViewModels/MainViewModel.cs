using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewtonRaphsonSolution.Models;
using NewtonRaphsonSolution.Services;
using OxyPlot;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NewtonRaphsonSolution.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly INewtonRaphsonService _newtonRaphsonService;
        private readonly IGraphService _graphService;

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

        // --- Gráfico y Animación ---
        public PlotModel ModeloGrafico => _graphService.Model;

        [ObservableProperty]
        private bool mostrarConstruccion;

        partial void OnMostrarConstruccionChanged(bool value)
        {
            if (IteracionSeleccionada != null)
            {
                _graphService.PlotIteration(IteracionSeleccionada, Expresion, value);
            }
        }

        [ObservableProperty]
        private NewtonIteration? iteracionSeleccionada;

        partial void OnIteracionSeleccionadaChanged(NewtonIteration? value)
        {
            if (value != null)
            {
                _graphService.PlotIteration(value, Expresion, MostrarConstruccion);
            }
        }

        [ObservableProperty]
        private bool isPlaying;

        public MainViewModel(INewtonRaphsonService newtonRaphsonService, IGraphService graphService)
        {
            _newtonRaphsonService = newtonRaphsonService;
            _graphService = graphService;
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
            IsPlaying = false;
            _graphService.Clear();

            // Pequeña pausa para permitir que la UI reaccione y muestre un indicador de carga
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

                if (Resultado.IteracionesLista.Any())
                {
                    // Determinar el rango X para dibujar la función principal basándonos en las iteraciones
                    double minX = Resultado.IteracionesLista.Min(i => Math.Min(i.Xn, i.XnMas1)) - 2;
                    double maxX = Resultado.IteracionesLista.Max(i => Math.Max(i.Xn, i.XnMas1)) + 2;
                    
                    if (Math.Abs(maxX - minX) < 1e-6) // Si min y max son iguales
                    {
                        minX -= 5;
                        maxX += 5;
                    }

                    _graphService.PlotFunction(Expresion, minX, maxX);
                    _graphService.ResetZoom();
                    IteracionSeleccionada = Resultado.IteracionesLista.First();
                }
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

        [RelayCommand]
        private async Task PlayAnimationAsync()
        {
            if (Resultado == null || !Resultado.IteracionesLista.Any()) return;
            
            IsPlaying = true;
            
            int startIndex = 0;
            if (IteracionSeleccionada != null)
            {
                startIndex = Resultado.IteracionesLista.IndexOf(IteracionSeleccionada);
                // Si estamos en la última, reproducimos desde el principio
                if (startIndex == Resultado.IteracionesLista.Count - 1)
                {
                    startIndex = 0;
                }
            }

            for (int i = startIndex; i < Resultado.IteracionesLista.Count; i++)
            {
                if (!IsPlaying) break; // Se pausó
                
                IteracionSeleccionada = Resultado.IteracionesLista[i];
                await Task.Delay(800); // 800ms por frame para que sea didáctico
            }

            IsPlaying = false;
        }

        [RelayCommand]
        private void PauseAnimation()
        {
            IsPlaying = false;
        }

        [RelayCommand]
        private void ResetAnimation()
        {
            IsPlaying = false;
            if (Resultado != null && Resultado.IteracionesLista.Any())
            {
                IteracionSeleccionada = Resultado.IteracionesLista.First();
            }
        }
    }
}
