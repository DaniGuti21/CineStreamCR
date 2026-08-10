using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using CineStreamCR.Extensions;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public LoginController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario = await _usuarioService.IniciarSesion(
                modelo.UsuarioCorreo,
                modelo.Contrasena);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View(modelo);
            }

            HttpContext.Session.SetInt32(
                "UsuarioId",
                usuario.UsuarioId);

            HttpContext.Session.SetString(
                "UsuarioNombre",
                usuario.Nombre);

            HttpContext.Session.SetString(
                "UsuarioRol",
                usuario.Rol);

            return RedirectToAction("Index", "Catalogo");
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario = new Usuario
            {
                Nombre = modelo.Nombre,
                UsuarioNombre = modelo.UsuarioNombre,
                Correo = modelo.Correo,
                Contrasena = modelo.Contrasena,
                Rol = "Cliente"
            };

            string resultado =
                await _usuarioService.RegistrarUsuario(usuario);

            if (resultado != "Usuario registrado correctamente.")
            {
                ViewBag.Error = resultado;
                return View(modelo);
            }

            TempData.ToastExito(resultado);

            return RedirectToAction("Index");
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
    }
}