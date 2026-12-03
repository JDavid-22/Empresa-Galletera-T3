using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CapaDatos.CierreOT;
using CapaEntidad.CierreOT;

namespace CapaLogica.CierreOT
{
    public sealed class logOrdenSalida
    {
        public static logOrdenSalida Instancia { get; } = new logOrdenSalida();
        private logOrdenSalida() { }
        public DataTable Pedidos(int origen) => datOrdenSalida.Instancia.Pedidos(origen);
        public DataTable Preparacion(int origen, int? pedido) => datOrdenSalida.Instancia.Preparacion(origen, pedido);
        public int Despachar(entOrdenTrabajoCierre ot, int? pedido, List<entCantidad> lineas, string nota)
        {
            if (ot == null || lineas.Count == 0 || lineas.Any(x => x.Cantidad <= 0))
                throw new ArgumentException("Seleccione la OT y componentes con cantidades positivas.");
            return datOrdenSalida.Instancia.Registrar(ot, pedido, lineas, nota);
        }
    }
}
