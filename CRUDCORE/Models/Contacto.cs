using System;
using System.Collections.Generic;

namespace CRUDCORE.Models;

public partial class Contacto
{
    public int IdContacto { get; set; }

    public string Nombre { get; set; }  

    public string Telefono { get; set; }

    public string Correo { get; set; }

    public string TituloIncidente { get; set; }
    public string Descripcion { get; set; }
    public string Lugar { get; set; }
    public DateTime Fecha { get; set; }
    public string Evidencia { get; set; }


}
