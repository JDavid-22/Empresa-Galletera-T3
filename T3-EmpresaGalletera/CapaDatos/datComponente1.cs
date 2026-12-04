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
    public class datComponente1
    {
        #region singleton
        private static readonly datComponente1 _instancia = new datComponente1();
        public static datComponente1 Instancia
        {
            get { return datComponente1._instancia; }
        }
        #endregion singleton

        #region metodos
        ////////////////////componentes de un equipo//////////////////////
        public List<entComponente2> ListarComponentePorEquipo(int equipoID)
        {
            SqlCommand cmd = null;
            List<entComponente2> lista = new List<entComponente2>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarComponentePorEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", equipoID);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entComponente2 c = new entComponente2();
                    c.ComponenteID = Convert.ToInt32(dr["ComponenteID"]);
                    c.Codigo = dr["Codigo"].ToString();
                    c.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    c.Nombre = dr["Nombre"].ToString();
                    c.Tipo = dr["Tipo"].ToString();
                    lista.Add(c);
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
