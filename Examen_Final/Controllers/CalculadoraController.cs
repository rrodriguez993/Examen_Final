using Microsoft.AspNetCore.Mvc;
using Examen_Final.Models;
using System.Text;

namespace Examen_Final.Controllers
{
    public class CalculadoraController : Controller
    {
        private static List<string> historial = new();

        public IActionResult Index()
        {
            var model = new CalculadoraModel
            {
                Historial = historial
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Calcular(CalculadoraModel model)
        {
            switch (model.Operacion)
            {
                case "+":
                    model.Resultado = model.Numero1 + model.Numero2;
                    break;

                case "-":
                    model.Resultado = model.Numero1 - model.Numero2;
                    break;

                case "*":
                    model.Resultado = model.Numero1 * model.Numero2;
                    break;

                case "/":

                    if (model.Numero2 == 0)
                    {
                        model.Mensaje = "No se puede dividir entre cero.";
                        model.Historial = historial;
                        return View("Index", model);
                    }

                    model.Resultado = model.Numero1 / model.Numero2;
                    break;
            }

            historial.Add(
                $"{DateTime.Now:HH:mm:ss} -> {model.Numero1} {model.Operacion} {model.Numero2} = {model.Resultado}"
            );

            model.Historial = historial;

            return View("Index", model);
        }

        public IActionResult Limpiar()
        {
            historial.Clear();

            return RedirectToAction("Index");
        }

        public FileResult ExportarCSV()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Historial");

            foreach (var item in historial)
            {
                sb.AppendLine(item);
            }

            return File(
                Encoding.UTF8.GetBytes(sb.ToString()),
                "text/csv",
                "HistorialCalculadora.csv");
        }
    }
}