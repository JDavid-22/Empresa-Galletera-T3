using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad.OrdenPedido;

namespace CapaDatos.OrdenPedido
{
    public sealed class datComponente
    {
        #region Singleton
        private static readonly datComponente _instancia = new datComponente();
        public static datComponente Instancia
        {
            get { return _instancia; }
        }
        private datComponente() { }
        #endregion

        #region Metodos
        public List<entComponente> ListarComponentes()
        {
            List<entComponente> lista = new List<entComponente>();
            using (SqlConnection cn = Conexion.Instancia.ConectarModulo("OrdenPedido"))
            using (SqlCommand cmd = new SqlCommand("dbo.opListarComponentes", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entComponente componente = new entComponente();
                        componente.Id = Convert.ToInt32(dr["ComponenteID"]);
                        componente.Codigo = dr["Codigo"].ToString();
                        componente.Descripcion = dr["Descripcion"].ToString();
                        componente.Unidad = dr["UnidadMedida"].ToString();
                        componente.Stock = Convert.ToInt32(dr["StockActual"]);
                        componente.Disponible = Convert.ToInt64(dr["Disponible"]);
                        lista.Add(componente);
                    }
                }
            }
            return lista;
        }
        #endregion
    }
}
