using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Extensions;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public LoginController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado<UsuarioSesionDto> resultado =
                await _usuarioService.IniciarSesion(
                    modelo.UsuarioCorreo,
                    modelo.Contrasena);

            if (!resultado.Exito || resultado.Valor is null)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            HttpContext.Session.SetInt32(SesionClaves.UsuarioId, resultado.Valor.UsuarioId);
            HttpContext.Session.SetString(SesionClaves.UsuarioNombre, resultado.Valor.Nombre);
            HttpContext.Session.SetString(SesionClaves.UsuarioRol, resultado.Valor.Rol);

            return RedirectToAction("Index", "Catalogo");
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _usuarioService.RegistrarUsuario(
                modelo.Nombre,
                modelo.UsuarioNombre,
                modelo.Correo,
                modelo.Contrasena);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
    }
}
