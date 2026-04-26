using System.ComponentModel.DataAnnotations;

namespace Dominio.Configuracion
{
    public class SqlConfig
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "La cadena de conexión Main es obligatoria.")]
        public string ConexionDB { get; set; }
        public int CommandTimeoutSegundos { get; set; }

    }
}
