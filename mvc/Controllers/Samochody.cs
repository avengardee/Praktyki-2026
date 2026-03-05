using Microsoft.AspNetCore.Mvc;
using mvc.Models;

namespace mvc.Controllers
{
    public class Samochody : Controller
    {
        public IActionResult Index()
        {
            var lista = new List<Samochod>()
        {
            new Samochod { Id = 1, Marka = "Aston Martin", Model = "Lagonda Series 1", Rok = 1973 },
            new Samochod { Id = 2, Marka = "Ferves", Model = "Ranger", Rok = 1985 },
            new Samochod { Id = 3, Marka = "International", Model = "Scout 80", Rok = 1961 }
        };

            return View(lista);
        }
    }
}
