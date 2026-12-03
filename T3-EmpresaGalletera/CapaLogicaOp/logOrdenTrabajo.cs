using System.Collections.Generic;
using CapaDatosOp;
using CapaEntidadOp;

namespace CapaLogicaOp
{
    public sealed class logOrdenTrabajo
    {
        #region Singleton
        private static readonly logOrdenTrabajo _instancia = new logOrdenTrabajo();
        public static logOrdenTrabajo Instancia
        {
            get { return _instancia; }
        }
        private logOrdenTrabajo() { }
        #endregion

        #region Metodos
        public List<entOrdenTrabajo> ListarOrdenes()
        {
            return datOrdenTrabajo.Instancia.ListarOrdenes();
        }
        #endregion
    }
}
