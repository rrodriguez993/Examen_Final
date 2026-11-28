namespace Examen_Final.Models
{
    public class CalculadoraModel
    {
        public double Numero1 { get; set; }

        public double Numero2 { get; set; }

        public string? Operacion { get; set; }

        public double Resultado { get; set; }

        public string? Mensaje { get; set; }

        public List<string> Historial { get; set; } = new();
    }
}