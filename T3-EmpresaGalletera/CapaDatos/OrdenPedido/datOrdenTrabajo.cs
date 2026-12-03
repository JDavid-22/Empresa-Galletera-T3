using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad.OrdenPedido;

namespace CapaDatos.OrdenPedido
{
    public sealed class datOrdenTrabajo
    {
        #region Singleton
        private static readonly datOrdenTrabajo _instancia = new datOrdenTrabajo();
        public static datOrdenTrabajo Instancia
        {
            get { return _instancia; }
        }
        private datOrdenTrabajo() { }
        #endregion

        #region Metodos
        public List<entOrdenTrabajo> ListarOrdenes()
        {
            List<entOrdenTrabajo> lista = new List<entOrdenTrabajo>();
            using (SqlConnection cn = Conexion.Instancia.ConectarModulo("OrdenPedido"))
            using (SqlCommand cmd = new SqlCommand("dbo.opListarOTAsignadas", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entOrdenTrabajo ot = new entOrdenTrabajo();
                        ot.Id = Convert.ToInt32(dr["OrdentrabajoID"]);
                        ot.Codigo = dr["Codigo"].ToString();
                        ot.Equipo = dr["Equipo"].ToString();
                        ot.Linea = dr["LineaProduccion"] as string;
                        ot.Mantenimiento = dr["TipoMantenimiento"].ToString();
                        ot.Fecha = Convert.ToDateTime(dr["FechaProgramada"]);
                        lista.Add(ot);
                    }
                }
            }
            return lista;
        }
        #endregion
    }
}
