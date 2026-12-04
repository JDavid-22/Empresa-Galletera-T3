using System.Collections.Generic;
using CapaDatos.OrdenPedido;
using CapaEntidad.OrdenPedido;

namespace CapaLogica.OrdenPedido
{
    public sealed class logOrdenTrabajoPedido
    {
        #region Singleton
        private static readonly logOrdenTrabajoPedido _instancia = new logOrdenTrabajoPedido();
        public static logOrdenTrabajoPedido Instancia
        {
            get { return _instancia; }
        }
        private logOrdenTrabajoPedido() { }
        #endregion

        #region Metodos
        public List<entOrdenTrabajoPedido> ListarOrdenes()
        {
            return datOrdenTrabajoPedido.Instancia.ListarOrdenes();
        }
        #endregion
    }
}
