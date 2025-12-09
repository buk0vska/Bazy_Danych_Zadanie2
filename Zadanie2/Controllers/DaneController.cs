using Microsoft.AspNetCore.Mvc;
using Zadanie2.Models;

namespace Zadanie2.Controllers
{
    public class DaneController : Controller
    {
        [HttpGet]
        public IActionResult Form()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Form(Dane dane)
        {
            if (ModelState.IsValid)
            {
                return View("Wynik", dane);
            }

            return View(dane);
        }

        public IActionResult Wynik(Dane dane)
        {
            return View(dane);
        }
    }
}