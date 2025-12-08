using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvaluacionTecnica.Data.Entities
{
    [Table("ROLE")]
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Usuario_Transaccion { get; set; } = "USER";

        public DateTime Fecha_Transaccion { get; set; } = DateTime.Now;
    }
}
