using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaMetro.Data;
using SistemaMetro.Models;

namespace SistemaMetro.Controllers
{
    public class TarjetaController : Controller
    {
        private readonly SistemaMetroContext _context;

        public TarjetaController(SistemaMetroContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdString))
            {
                return RedirectToAction("Login", "Account");
            }

            int usuarioId = int.Parse(usuarioIdString);

            var tarjetas = await _context.Tarjeta
                .Include(t => t.IdTipoTarjetaNavigation)
                .Where(t => t.IdUsuario == usuarioId)
                .ToListAsync();

            return View(tarjetas);
        }

        public IActionResult Create()
        {
            ViewData["IdTipoTarjeta"] = new SelectList(_context.TipoTarjeta, "IdTipoTarjeta", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int IdTipoTarjeta)
        {
            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdString))
            {
                return RedirectToAction("Login", "Account");
            }

            var tarjeta = new Tarjeta
            {
                IdUsuario = int.Parse(usuarioIdString),
                IdTipoTarjeta = IdTipoTarjeta,
                Saldo = 0,
                Estado = "ACTIVA",
                NumeroTarjeta = GenerarNumeroTarjeta()
            };

            _context.Add(tarjeta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Historial(int id)
        {
            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdString))
            {
                return RedirectToAction("Login", "Account");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var tarjeta = await _context.Tarjeta
                .Include(t => t.Transaccions)
                .FirstOrDefaultAsync(m => m.IdTarjeta == id && m.IdUsuario == usuarioId);

            if (tarjeta == null)
            {
                return NotFound();
            }

            return View(tarjeta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdString)) return RedirectToAction("Login", "Account");
            int usuarioId = int.Parse(usuarioIdString);

            var tarjeta = await _context.Tarjeta
                                        .FirstOrDefaultAsync(t => t.IdTarjeta == id && t.IdUsuario == usuarioId);

            if (tarjeta == null) return NotFound();

            if (tarjeta.Estado == "ACTIVA")
            {
                tarjeta.Estado = "BLOQUEADA";
            }
            else
            {
                tarjeta.Estado = "ACTIVA";
            }

            _context.Update(tarjeta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private string GenerarNumeroTarjeta()
        {
            Random random = new Random();
            return $"{random.Next(1000, 9999)}-{random.Next(1000, 9999)}-{random.Next(1000, 9999)}";
        }
    }
}