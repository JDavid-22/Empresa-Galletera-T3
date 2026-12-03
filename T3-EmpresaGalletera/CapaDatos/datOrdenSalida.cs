using System;
using System.Collections.Generic;
using System.Data;
using CapaEntidad.CierreOT;
using static CapaDatos.CierreOT.ConsultasCierre;

namespace CapaDatos.CierreOT
{
    public sealed class datOrdenSalida
    {
        public static datOrdenSalida Instancia { get; } = new datOrdenSalida();
        private datOrdenSalida() { }
        public DataTable Pedidos(int origen) => ConsultasCierre.Instancia.Consultar("cotPedidos", Entero("@Origen", origen));
        public DataTable Preparacion(int origen, int? pedido) => ConsultasCierre.Instancia.Consultar("cotPreparacion",
            Entero("@Origen", origen), Entero("@Pedido", pedido));
        public int Registrar(entOrdenTrabajoCierre ot, int? pedido, List<entCantidad> lineas, string nota)
        {
            var fila = ConsultasCierre.Instancia.Consultar("cotDespachar", Entero("@Origen", ot.Origen),
                Entero("@Revision", ot.Revision), Entero("@Pedido", pedido), Detalle(lineas), Texto("@Nota", nota, 200)).Rows[0];
            return Convert.ToInt32(fila["Salida"]);
        }
    }
}
