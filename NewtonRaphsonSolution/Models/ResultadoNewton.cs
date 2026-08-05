using System.Collections.Generic;

namespace NewtonRaphsonSolution.Models
{
    public class ResultadoNewton
    {
        public double? Raiz { get; set; }
        public bool Convergio { get; set; }
        public int Iteraciones { get; set; }
        public double? ErrorFinal { get; set; }
        public string MetodoDerivacion { get; set; } = string.Empty;
        public List<NewtonIteration> IteracionesLista { get; set; } = new List<NewtonIteration>();
        public string Mensaje { get; set; } = string.Empty;
        public double? TiempoMs { get; set; }
    }
}
