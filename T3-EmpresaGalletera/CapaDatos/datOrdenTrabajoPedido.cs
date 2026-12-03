using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad.OrdenPedido;

namespace CapaDatos.OrdenPedido
{
    public sealed class datOrdenTrabajoPedido
    {
        #region Singleton
        private static readonly datOrdenTrabajoPedido _instancia = new datOrdenTrabajoPedido();
        public static datOrdenTrabajoPedido Instancia
        {
            get { return _instancia; }
        }
        private datOrdenTrabajoPedido() { }
        #endregion

        #region Metodos
        public List<entOrdenTrabajoPedido> ListarOrdenes()
        {
            List<entOrdenTrabajoPedido> lista = new List<entOrdenTrabajoPedido>();
            using (SqlConnection cn = Conexion.Instancia.ConectarModulo("OrdenPedido"))
            using (SqlCommand cmd = new SqlCommand("dbo.opListarOTAsignadas", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entOrdenTrabajoPedido ot = new entOrdenTrabajoPedido();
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
