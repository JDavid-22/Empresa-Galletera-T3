using System;
using System.ComponentModel;

namespace CapaEntidad.OrdenPedido
{
    public class entDetallePedido
    {
        [Browsable(false)] public int Id { get; set; }
        public string Componente { get; set; }
        public int Cantidad { get; set; }
        public long Disponible { get; set; }
        public long Faltante => Math.Max(0, Cantidad - Math.Max(0, Disponible));
    }
}
