using System.Data;
using CapaDatos.OrdenPedido;

namespace CapaLogica.OrdenPedido
{
    public sealed class logSolicitudReprogramacion
    {
        #region Singleton
        private static readonly logSolicitudReprogramacion _instancia = new logSolicitudReprogramacion();
        public static logSolicitudReprogramacion Instancia
        {
            get { return _instancia; }
        }
        private logSolicitudReprogramacion() { }
        #endregion

        #region Metodos
        public DataTable ListarReprogramaciones()
        {
            return datSolicitudReprogramacion.Instancia.ListarReprogramaciones();
        }
        #endregion
    }
}
