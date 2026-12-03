using System.Data;
using System.Data.SqlClient;

namespace CapaDatosOp
{
    public sealed class datSolicitudReprogramacion
    {
        #region Singleton
        private static readonly datSolicitudReprogramacion _instancia = new datSolicitudReprogramacion();
        public static datSolicitudReprogramacion Instancia
        {
            get { return _instancia; }
        }
        private datSolicitudReprogramacion() { }
        #endregion

        #region Metodos
        public DataTable ListarReprogramaciones()
        {
            DataTable solicitudes = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo.opListarReprogramaciones", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    solicitudes.Load(dr);
                }
            }
            return solicitudes;
        }
        #endregion
    }
}
