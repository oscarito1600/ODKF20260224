using Microsoft.AspNetCore.Mvc;

namespace ODKF20260224.Controllers
{
    public class SumaController : Controller
    {
        // Esta es la vista principal (el formulario)
        public IActionResult Index()
        {
            return View();
        }

        // Este método procesa la suma
        [HttpPost]
        public IActionResult Calcular(double num1, double num2)
        {
            double resultado = num1 + num2;

            // Pasamos el resultado a la vista usando ViewBag
            ViewBag.Resultado = resultado;
            ViewBag.Num1 = num1;
            ViewBag.Num2 = num2;

            return View("Index");
        }
    }
}
