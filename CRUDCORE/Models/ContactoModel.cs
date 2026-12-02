using System.ComponentModel.DataAnnotations;

namespace CRUDCORE.Models
{
    public class ContactoModel
    {
        public int IdContacto { get; set; }

        [Required(ErrorMessage = "El campo Nombre es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El campo Telefono es obligatorio")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "El campo Correo es obligatorio")]
        public string Correo { get; set; }

        public bool MostrarEnPrincipal { get; set; } // NUEVO

        // NUEVOS CAMPOS


        // NUEVOS CAMPOS
        [Required(ErrorMessage = "El campo Título del incidente es obligatorio")]
        public string TituloIncidente { get; set; }

        [Required(ErrorMessage = "El campo Descripción es obligatorio")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El campo Lugar es obligatorio")]
        public string Lugar { get; set; }

        [Required(ErrorMessage = "El campo Fecha es obligatorio")]
        [DataType(DataType.DateTime)]
        public DateTime Fecha { get; set; }

        public string Evidencia { get; set; } // ruta o nombre del archivo
    }
}