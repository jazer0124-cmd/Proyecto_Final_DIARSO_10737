using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaMetro.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public string DNI { get; set; } = null!;
        public string NombreCompleto { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        //
        public int? IdRol { get; set; }

        [ForeignKey("IdRol")]
        public virtual Rol? IdRolNavigation { get; set; }

        public virtual ICollection<Tarjeta> Tarjeta { get; set; } = new List<Tarjeta>();
    }
}