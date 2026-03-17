using System.ComponentModel.DataAnnotations;

namespace Prueba.Models
{
    public class Personas
    {
        [Key]
        public int IdPersona { get; set; } 
        public string Clave { get; set; } = string.Empty;
        public string ApPaterno { get; set; } = string.Empty;
        public string ApMaterno { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaNacimiento { get; set; }
        public int IdPais { get; set; }
        public List<Empleos> MisEmpleos { get; set; } = new List<Empleos>();
       
        public int EdadActual
        {
            get
            {
                var hoy = DateTime.Today;
                var edad = hoy.Year - FechaNacimiento.Year;
                if (FechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
                return edad;
            }
        }
        public decimal PromedioSueldo { get; set; }
    }
}
