using Microsoft.AspNetCore.Mvc;
using MvcCoreCryptography.Models;
using MvcCoreCryptography.Repositories;
using System.Threading.Tasks;

namespace MvcCoreCryptography.Controllers
{
    public class UsuariosController : Controller
    {
        private IRepositoryUsuarios repo;

        public UsuariosController(IRepositoryUsuarios repo)
        {
            this.repo = repo;
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string nombre, string email, string imagen, string pass)
        {
            await repo.RegisterUserAsync(nombre, email, imagen, pass);
            ViewData["Mensaje"] = "Usuario en el sistema !!!";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string pass)
        {
            Usuario usuario = await repo.LogInUserAsync(email, pass);
            if (usuario == null)
            {
                ViewData["Mensaje"] = "Credenciales incorrectas :(";
                return View();
            }
            else
            {
                return View(usuario);
            }
        }
    }
}
