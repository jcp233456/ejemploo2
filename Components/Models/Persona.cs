using System.ComponentModel.DataAnnotations;

namespace ejemplo_2.Components.Models
{
    public class Persona
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; } = String.Empty;
        public string Apellido { get; set; } = String.Empty;
        public string Direccion { get; set; } = String.Empty;

        public DateTime FechaNacimiento { get; set; }

        public int CalcularEdad()
        {
            return 0;
        }
    }
}
