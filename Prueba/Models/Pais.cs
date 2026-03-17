using System.ComponentModel.DataAnnotations;

namespace Prueba.Models
{
    public class Pais
    {
        [Key]
        public int IdPais { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
