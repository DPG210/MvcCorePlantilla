using Microsoft.AspNetCore.Mvc;
using MvcCorePlantilla.Models;
using MvcCorePlantilla.Repositories;

namespace MvcCorePlantilla.Controllers
{
    public class AlumnosController : Controller
    {
        private RepositoryAlumnos repo;
        public AlumnosController()
        {
            this.repo= new RepositoryAlumnos();
        }
        public IActionResult Index()
        {
            List<Alumno> alumnado = this.repo.GetAlumnos();
            return View(alumnado);
        }
        public IActionResult Detalles(int id)
        {
            AlumnoDatos alum = this.repo.FindAlumno(id);
            return View(alum);
        }
    }
}
