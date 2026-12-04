using System;
using System.ComponentModel;

namespace CapaEntidad.OrdenPedido
{
    public class entOrdenTrabajoPedido
    {
        [Browsable(false)] public int Id { get; set; }
        [DisplayName("Orden de trabajo")] public string Codigo { get; set; }
        public string Equipo { get; set; }
        [DisplayName("Línea")] public string Linea { get; set; }
        public string Mantenimiento { get; set; }
        [DisplayName("Fecha programada")] public DateTime Fecha { get; set; }
    }
}
