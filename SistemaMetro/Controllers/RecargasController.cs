using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaMetro.Data;
using SistemaMetro.Models;

namespace SistemaMetro.Controllers
{
    public class RecargasController : Controller
    {
        private readonly SistemaMetroContext _context;

        public RecargasController(SistemaMetroContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? idTarjetaSeleccionada)
        {
            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdString))
            {
                return RedirectToAction("Login", "Account");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var tarjetas = _context.Tarjeta
                                   .Where(t => t.IdUsuario == usuarioId)
                                   .Select(t => new {
                                       IdTarjeta = t.IdTarjeta,
                                       Display = $"{t.NumeroTarjeta} - (Saldo: S/ {t.Saldo})"
                                   })
                                   .ToList();

            if (!tarjetas.Any())
            {
                return RedirectToAction("Create", "Tarjeta");
            }

            ViewBag.Tarjetas = new SelectList(tarjetas, "IdTarjeta", "Display", idTarjetaSeleccionada);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Recargar(int IdTarjeta, decimal Monto)
        {
            if (Monto < 1 || Monto > 100)
            {
                ViewBag.Error = "El monto debe ser entre S/ 1.00 y S/ 100.00";
                return await RecargarVistaError();
            }

            var tarjeta = await _context.Tarjeta.FindAsync(IdTarjeta);

            if (tarjeta == null)
            {
                ViewBag.Error = "Tarjeta no encontrada.";
                return await RecargarVistaError();
            }

            tarjeta.Saldo += Monto;

            var transaccion = new Transaccion
            {
                IdTarjeta = IdTarjeta,
                Monto = Monto,
                TipoMovimiento = "RECARGA",
                Fecha = DateTime.Now
            };

            _context.Transaccion.Add(transaccion);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Tarjeta");
        }

        private async Task<IActionResult> RecargarVistaError()
        {
            var usuarioId = int.Parse(HttpContext.Session.GetString("UsuarioId"));
            var tarjetas = await _context.Tarjeta
                                   .Where(t => t.IdUsuario == usuarioId)
                                   .Select(t => new { IdTarjeta = t.IdTarjeta, Display = t.NumeroTarjeta })
                                   .ToListAsync();
            ViewBag.Tarjetas = new SelectList(tarjetas, "IdTarjeta", "Display");
            return View("Index");
        }
    }
}