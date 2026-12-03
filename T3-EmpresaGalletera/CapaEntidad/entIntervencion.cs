using System.Collections.Generic;
namespace CapaEntidad.CierreOT
{
    public class entIntervencion
    {
        public entOrdenTrabajoCierre OT { get; set; }
        public string Accion { get; set; }
        public string Nota { get; set; }
        public decimal? Horas { get; set; }
        public decimal? Tarifa { get; set; }
        public List<entCantidad> Devoluciones { get; set; } = new List<entCantidad>();
    }
}
