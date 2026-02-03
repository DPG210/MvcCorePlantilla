using Microsoft.AspNetCore.Mvc;
using MvcCorePlantilla.Models;
using MvcCorePlantilla.Repositories;

namespace MvcCorePlantilla.Controllers
{
    public class PlantillaController : Controller
    {
        private RepositoryPlantilla repo;
        public PlantillaController()
        {
            this.repo = new RepositoryPlantilla();
        }
        public IActionResult Index()
        {
            List<Trabajador> plantilla = this.repo.GetPlantilla();
            return View(plantilla);
        }
        public IActionResult Buscador()
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewData["funciones"] = funciones;
            return View();
        }
        [HttpPost]
        public IActionResult Buscador(string funcion)
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewData["funciones"] = funciones;
            ResumenPlantilla resum = this.repo.GetPlantillaOficio(funcion);
            return View(resum);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Trabajador trabajador)
        {
            this.repo.InsertPlantilla(trabajador.CodHospital,trabajador.SalaCod,trabajador.EmpeladoNo,trabajador.Apellido,
                trabajador.Funcion,trabajador.T,trabajador.Salario);
            return RedirectToAction("index");
        }

        public IActionResult Edit(int id)
        {
            Trabajador trab=this.repo.GetPlantillaDetails(id);
            return View(trab);
        }
        [HttpPost]
        public IActionResult Edit(Trabajador trabajador)
        {
            this.repo.InsertPlantilla(trabajador.CodHospital, trabajador.SalaCod, trabajador.EmpeladoNo, trabajador.Apellido,
                trabajador.Funcion, trabajador.T, trabajador.Salario);
            return RedirectToAction("index");
        }

        public IActionResult Delete(int id)
        {
            this.repo.DeletePlantilla(id);
            return RedirectToAction("index");
        }
    }
}
