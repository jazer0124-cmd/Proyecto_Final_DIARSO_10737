using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaMetro.Models
{
    public class Tarjeta
    {
        [Key]
        public int IdTarjeta { get; set; }
        public string NumeroTarjeta { get; set; } = null!;
        public decimal? Saldo { get; set; }
        public string? Estado { get; set; }
//-
        public int? IdUsuario { get; set; }
        public int? IdTipoTarjeta { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario? IdUsuarioNavigation { get; set; }

        [ForeignKey("IdTipoTarjeta")]
        public virtual TipoTarjeta? IdTipoTarjetaNavigation { get; set; }

        public virtual ICollection<Transaccion> Transaccions { get; set; } = new List<Transaccion>();
    }
}