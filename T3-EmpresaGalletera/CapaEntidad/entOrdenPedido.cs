using System;
using System.ComponentModel;

namespace CapaEntidad.OrdenPedido
{
    public class entOrdenPedido
    {
        public entOrdenTrabajoPedido OT { get; set; }
        public string Referencia { get; } = Guid.NewGuid().ToString("N").Substring(0, 17);
        public BindingList<entDetallePedido> Detalle { get; } = new BindingList<entDetallePedido>();
        public string Observacion { get; set; }
        public string Motivo { get; set; }
        public DateTime? NuevaFecha { get; set; }
    }
}
