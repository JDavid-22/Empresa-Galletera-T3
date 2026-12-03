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
    public class Dat_TipoIncidencia
    {
        #region Sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Dat_TipoIncidencia _instancia = new Dat_TipoIncidencia();
        //privado para evitar la instanciación directa
        public static Dat_TipoIncidencia Instancia
        {
            get
            {
                return Dat_TipoIncidencia._instancia;
            }
        }
        #endregion Singleton
        #region Metodos
        //////////////////// Listar TipoIncidencia
        public List<Ent_TipoIncidencia> ListarTipoincidencia()
        {
            SqlConnection cn = null;
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<Ent_TipoIncidencia> lista = new List<Ent_TipoIncidencia>();
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarTipoincidencia", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Ent_TipoIncidencia e = new Ent_TipoIncidencia();
                    e.TipoincidenciaID = Convert.ToInt32(dr["TipoincidenciaID"]);
                    e.codigo = dr["codigo"].ToString();
                    e.descripcion = dr["descripcion"].ToString();
                    e.estado = Convert.ToBoolean(dr["estado"]);
                    lista.Add(e);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return lista;
        }
        /////////////////////// Insertar TipoIncidencia
        public Boolean InsertaTipoincidencia(Ent_TipoIncidencia e)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarTipoincidencia", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@descripcion", e.descripcion);
                cmd.Parameters.AddWithValue("@estado", e.estado);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    inserta = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return inserta;
        }
        ////////////////////////// Editar TipoIncidencia
        public Boolean EditaTipoincidencia(Ent_TipoIncidencia e)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarTipoincidencia", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoincidenciaID", e.TipoincidenciaID);
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@descripcion", e.descripcion);
                cmd.Parameters.AddWithValue("@estado", e.estado);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    edita = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return edita;
        }
        /////////////////////// Deshabilitar TipoIncidencia
        public Boolean DeshabilitarTipoincidencia(Ent_TipoIncidencia e)
        {
            SqlCommand cmd = null;
            Boolean deshabilita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarTipoincidencia", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoincidenciaID", e.TipoincidenciaID);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    deshabilita = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return deshabilita;
        }
        #endregion Metodos
    }
}
