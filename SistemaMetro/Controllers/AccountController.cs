using Microsoft.AspNetCore.Mvc;
using SistemaMetro.Data;
using SistemaMetro.Models;
using System.Security.Cryptography;
using System.Text;

namespace SistemaMetro.Controllers
{
    public class AccountController : Controller
    {
        private readonly SistemaMetroContext _context;

        public AccountController(SistemaMetroContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Usuario usuario, string password)
        {
            if (_context.Usuario.Any(u => u.DNI == usuario.DNI))
            {
                ViewBag.Error = "Este DNI ya está registrado.";
                return View();
            }

            usuario.IdRol = 2;
            usuario.PasswordHash = HashPassword(password);

            try
            {
                _context.Usuario.Add(usuario);
                await _context.SaveChangesAsync();

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ocurrió un error al guardar: " + ex.Message;
                return View();
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string dni, string password)
        {
            string hashInput = HashPassword(password);

            var usuario = _context.Usuario
                                  .FirstOrDefault(u => u.DNI == dni && u.PasswordHash == hashInput);

            if (usuario != null)
            {
                HttpContext.Session.SetString("UsuarioId", usuario.IdUsuario.ToString());
                HttpContext.Session.SetString("Nombre", usuario.NombreCompleto);

                HttpContext.Session.SetString("Rol", usuario.IdRol?.ToString() ?? "0");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "DNI o Contraseña incorrectos. Inténtalo de nuevo.";
                return View();
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}