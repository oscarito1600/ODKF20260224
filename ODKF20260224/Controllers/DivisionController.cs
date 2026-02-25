using Microsoft.AspNetCore.Mvc;

namespace ODKF20260224.Controllers
{
    public class DivisionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calcular(double numero1, double numero2)
        {
            if (numero2 == 0)
            {
                ViewBag.Resultado = "No se puede dividir entre cero.";
            }
            else
            {
                double resultado = numero1 / numero2;
                ViewBag.Resultado = "Resultado: " + resultado;
            }

            return View("Index");
        }
    }
}