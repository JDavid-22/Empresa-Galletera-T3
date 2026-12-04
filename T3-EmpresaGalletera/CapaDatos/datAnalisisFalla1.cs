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
    public class datAnalisisFalla1
    {
        #region singleton
        private static readonly datAnalisisFalla1 _instancia = new datAnalisisFalla1();
        public static datAnalisisFalla1 Instancia
        {
            get { return datAnalisisFalla1._instancia; }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Análisis de fallas////////////////////////
        public List<entAnalisisFalla2> ListarAnalisisFalla()
        {
            SqlCommand cmd = null;
            List<entAnalisisFalla2> lista = new List<entAnalisisFalla2>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarAnalisisFalla", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entAnalisisFalla2 a = new entAnalisisFalla2();
                    a.AnalisisdeFallasID = Convert.ToInt32(dr["AnalisisdeFallasID"]);
                    a.CausaRaiz = dr["CausaRaiz"].ToString();
                    a.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    a.FrecuenciaParada = Convert.ToInt32(dr["FrecuenciaParada"]);
                    a.NivelRecurrencia = dr["NivelRecurrencia"].ToString();
                    lista.Add(a);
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
