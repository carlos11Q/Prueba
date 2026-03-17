using System.ComponentModel.DataAnnotations;

namespace Prueba.Models
{
    public class Empleos
    {
        public int IdEmpleo { get; set; }
        public int IdPersona { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaIngreso { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaBaja { get; set; }
        public decimal Sueldo { get; set; }
    }
}
