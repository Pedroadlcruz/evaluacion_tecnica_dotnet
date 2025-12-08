using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvaluacionTecnica.Data.Entities
{
    [Table("USUARIO")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Role")]
        public int RoleId { get; set; }
        public virtual Role? Role { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        public long Cedula { get; set; }

        [Required]
        [StringLength(50)]
        public string Usuario_Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Contrasena { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime Fecha_Nacimiento { get; set; }

        [Required]
        [StringLength(50)]
        public string Usuario_Transaccion { get; set; } = "USER";

        public DateTime Fecha_Transaccion { get; set; } = DateTime.Now;
    }
}
