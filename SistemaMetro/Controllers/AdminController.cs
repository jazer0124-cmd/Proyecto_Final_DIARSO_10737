using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMetro.Data;

namespace SistemaMetro.Controllers
{
    public class AdminController : Controller
    {
        private readonly SistemaMetroContext _context;

        public AdminController(SistemaMetroContext context)
        {
            _context = context;
        }

        private bool EsAdmin()
        {
            var rol = HttpContext.Session.GetString("Rol");
            return rol == "1";
        }

        public IActionResult Index()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        public async Task<IActionResult> Usuarios()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var usuarios = await _context.Usuario
                                         .Include(u => u.IdRolNavigation)
                                         .ToListAsync();
            return View(usuarios);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var usuario = await _context.Usuario
                                        .Include(u => u.Tarjeta)
                                        .ThenInclude(t => t.Transaccions)
                                        .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
            {
                return NotFound();
            }

            var idActual = HttpContext.Session.GetString("UsuarioId");
            if (idActual == id.ToString())
            {
                return RedirectToAction(nameof(Usuarios));
            }

            if (usuario.Tarjeta != null)
            {
                foreach (var tarjeta in usuario.Tarjeta)
                {
                    if (tarjeta.Transaccions != null)
                    {
                        _context.Transaccion.RemoveRange(tarjeta.Transaccions);
                    }
                }
                _context.Tarjeta.RemoveRange(usuario.Tarjeta);
            }

            _context.Usuario.Remove(usuario);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Usuarios));
        }
        public IActionResult Reportes()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            decimal totalRecargas = _context.Transaccion
                                            .Where(t => t.TipoMovimiento == "RECARGA")
                                            .Sum(t => t.Monto);

            int totalViajes = _context.Transaccion
                                      .Count(t => t.TipoMovimiento == "VIAJE");

            ViewBag.Ingresos = totalRecargas;
            ViewBag.Viajes = totalViajes;

            return View();
        }
    }
}