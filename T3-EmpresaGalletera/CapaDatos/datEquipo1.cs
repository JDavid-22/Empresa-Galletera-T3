using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class datEquipo1
    {
        #region singleton
        //Patron Singleton
        private static readonly datEquipo1 _instancia = new datEquipo1();
        public static datEquipo1 Instancia
        {
            get { return datEquipo1._instancia; }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Equipos
        public List<entEquipo2> ListarEquipo()
        {
            SqlCommand cmd = null;
            List<entEquipo2> lista = new List<entEquipo2>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar(); //singleton
                cmd = new SqlCommand("spListarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entEquipo2 eq = new entEquipo2();
                    eq.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    eq.Codigo = dr["Codigo"].ToString();
                    eq.Nombre = dr["Nombre"].ToString();
                    eq.LineaProduccion = dr["LineaProduccion"].ToString();
                    lista.Add(eq);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (cmd != null) cmd.Connection.Close();
            }
            return lista;
        }
        #endregion metodos
    }
}
