using System.Collections.Generic;
using CapaDatos.OrdenPedido;
using CapaEntidad.OrdenPedido;

namespace CapaLogica.OrdenPedido
{
    public sealed class logComponente
    {
        #region Singleton
        private static readonly logComponente _instancia = new logComponente();
        public static logComponente Instancia
        {
            get { return _instancia; }
        }
        private logComponente() { }
        #endregion

        #region Metodos
        public List<entComponente> ListarComponentes()
        {
            return datComponente.Instancia.ListarComponentes();
        }
        #endregion
    }
}
