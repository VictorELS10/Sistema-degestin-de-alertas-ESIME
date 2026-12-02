namespace ALERTAS.Models
{
    public class Alertas
    {
        public int IdAlerta { get; set; }
        public string TituloIncidente { get; set; }
        public string Descripcion { get; set; }
        public string Lugar { get; set; }
        public DateTime? Fecha { get; set; }
        public string Evidencia { get; set; }
        public int? IdEstatus { get; set; }
        public int? IdArea { get; set; }



    }
}
