using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaMetro.Models
{
    public class Transaccion
    {
        [Key]
        public int IdTransaccion { get; set; }
        public DateTime? Fecha { get; set; }
        public decimal Monto { get; set; }
        public string TipoMovimiento { get; set; } = null!;

        public int? IdTarjeta { get; set; }

        [ForeignKey("IdTarjeta")]
        public virtual Tarjeta? IdTarjetaNavigation { get; set; }
    }
}