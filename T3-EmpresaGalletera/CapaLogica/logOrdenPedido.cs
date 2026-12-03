using System;
using System.Linq;
using CapaDatos.OrdenPedido;
using CapaEntidad.OrdenPedido;

namespace CapaLogica.OrdenPedido
{
    public sealed class logOrdenPedido
    {
        #region Singleton
        private static readonly logOrdenPedido _instancia = new logOrdenPedido();
        public static logOrdenPedido Instancia
        {
            get { return _instancia; }
        }
        private logOrdenPedido() { }
        #endregion

        #region Metodos
        public bool RequiereCompra(entOrdenPedido pedido) => pedido.Detalle.Any(d => d.Faltante > 0);

        public string Registrar(entOrdenPedido pedido)
        {
            Validar(pedido);
            return datOrdenPedido.Instancia.Registrar(pedido, RequiereCompra(pedido));
        }
        #endregion

        #region Validaciones
        private void Validar(entOrdenPedido pedido)
        {
            if (pedido?.OT == null || pedido.Detalle.Count == 0)
                throw new ArgumentException("Seleccione una OT y agregue al menos un componente.");
            if (pedido.Detalle.Any(d => d.Id <= 0 || d.Cantidad <= 0) ||
                pedido.Detalle.GroupBy(d => d.Id).Any(g => g.Count() > 1))
                throw new ArgumentException("Cada componente debe aparecer una vez, con una cantidad positiva.");
            if (pedido.Observacion?.Length > 250 || pedido.Motivo?.Length > 200)
                throw new ArgumentException("La observación admite 250 caracteres y el motivo admite 200.");
            bool compra = RequiereCompra(pedido);
            if (compra && (string.IsNullOrWhiteSpace(pedido.Motivo) || !pedido.NuevaFecha.HasValue ||
                pedido.NuevaFecha <= DateTime.Now || pedido.NuevaFecha <= pedido.OT.Fecha))
                throw new ArgumentException("Para solicitar la compra, indique un motivo y una fecha futura posterior a la programada.");
        }
        #endregion
    }
}
