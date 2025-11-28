using System.ComponentModel.DataAnnotations;

namespace SistemaMetro.Models
{
    public class TipoTarjeta
    {
        [Key]
        public int IdTipoTarjeta { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Tarifa { get; set; }

        public virtual ICollection<Tarjeta> Tarjetas { get; set; } = new List<Tarjeta>();
    }
}