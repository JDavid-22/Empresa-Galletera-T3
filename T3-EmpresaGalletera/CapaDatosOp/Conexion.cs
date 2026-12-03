using System.Configuration;
using System.Data.SqlClient;

namespace CapaDatosOp
{
    public sealed class Conexion
    {
        #region Singleton
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia
        {
            get { return _instancia; }
        }
        private Conexion() { }
        #endregion

        public SqlConnection Conectar()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["OrdenPedido"].ConnectionString);
        }
    }
}
