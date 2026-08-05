namespace NewtonRaphsonSolution.Models
{
    public class NewtonIteration
    {
        public int Numero { get; set; }
        public double Xn { get; set; }
        public double FXn { get; set; }
        public double FPrimaXn { get; set; }
        public double Correccion { get; set; }
        public double XnMas1 { get; set; }
        public double Error { get; set; }
        public double? TiempoParcialMs { get; set; }
    }
}
