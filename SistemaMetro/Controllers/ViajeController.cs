using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaMetro.Data;
using SistemaMetro.Models;

namespace SistemaMetro.Controllers
{
    public class ViajeController : Controller
    {
        private readonly SistemaMetroContext _context;

        public ViajeController(SistemaMetroContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdString))
            {
                return RedirectToAction("Login", "Account");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var tarjetas = _context.Tarjeta
                                   .Include(t => t.IdTipoTarjetaNavigation)
                                   .Where(t => t.IdUsuario == usuarioId && t.Estado == "ACTIVA")
                                   .Select(t => new {
                                       IdTarjeta = t.IdTarjeta,
                                       Display = $"{t.NumeroTarjeta} - ({t.IdTipoTarjetaNavigation.Nombre}: S/ {t.IdTipoTarjetaNavigation.Tarifa})"
                                   })
                                   .ToList();

            if (!tarjetas.Any())
            {
                TempData["Mensaje"] = "Necesitas una tarjeta activa para viajar.";
                return RedirectToAction("Index", "Tarjeta");
            }

            ViewBag.Tarjetas = new SelectList(tarjetas, "IdTarjeta", "Display");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcesarViaje(int IdTarjeta)
        {
            var tarjeta = await _context.Tarjeta
                                        .Include(t => t.IdTipoTarjetaNavigation)
                                        .FirstOrDefaultAsync(t => t.IdTarjeta == IdTarjeta);

            if (tarjeta == null) return RedirectToAction("Index");

            decimal costoPasaje = tarjeta.IdTipoTarjetaNavigation.Tarifa;

            if (tarjeta.Saldo < costoPasaje)
            {
                ViewBag.Error = $"Saldo insuficiente. Necesitas S/ {costoPasaje} y tienes S/ {tarjeta.Saldo}";

                return await RecargarVistaError(tarjeta.IdUsuario.Value);
            }

            tarjeta.Saldo -= costoPasaje;

            var transaccion = new Transaccion
            {
                IdTarjeta = IdTarjeta,
                Monto = costoPasaje,
                TipoMovimiento = "VIAJE",
                Fecha = DateTime.Now
            };

            _context.Transaccion.Add(transaccion);
            await _context.SaveChangesAsync();

            ViewBag.Exito = $"¡Buen viaje! Se cobró S/ {costoPasaje} (Tarifa: {tarjeta.IdTipoTarjetaNavigation.Nombre}). Nuevo saldo: S/ {tarjeta.Saldo}";

            return await RecargarVistaError(tarjeta.IdUsuario.Value);
        }

        private async Task<IActionResult> RecargarVistaError(int usuarioId)
        {
            var tarjetas = await _context.Tarjeta
                                   .Include(t => t.IdTipoTarjetaNavigation)
                                   .Where(t => t.IdUsuario == usuarioId && t.Estado == "ACTIVA")
                                   .Select(t => new {
                                       IdTarjeta = t.IdTarjeta,
                                       Display = $"{t.NumeroTarjeta} - ({t.IdTipoTarjetaNavigation.Nombre}: S/ {t.IdTipoTarjetaNavigation.Tarifa})"
                                   })
                                   .ToListAsync();
            ViewBag.Tarjetas = new SelectList(tarjetas, "IdTarjeta", "Display");
            return View("Index");
        }
    }
}