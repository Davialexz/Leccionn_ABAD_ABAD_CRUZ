using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leccionn_ABAD_ABAD_CRUZ.Models
{
    [Table("CERDO")]
    public class Cerdo
    {
        public Cerdo(int id, string nombre, string alimentacion, int edad, string color, decimal peso, string genero)
        {
            Id = id;
            Nombre = nombre;
            Alimentacion = alimentacion;
            Edad = edad;
            Color = color;
            Peso = peso;
            Genero = genero;
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("NOMBRE")]

        public string Nombre { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("ALIMENTACION")]
        public string Alimentacion { get; set; }
        [Required]
        [Column("EDAD")]
        public int Edad { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("COLOR")]
        public string Color { get; set; }
        [Required]
        [Column("FECHA_REGISTRO")]

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        [Required]
        [Column("PESO", TypeName = "decimal(10,2)")]
        public decimal Peso { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("GENERO")]
        public string Genero { get; set; }
    }
}
