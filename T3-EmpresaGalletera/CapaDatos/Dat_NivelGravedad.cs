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
    public class Dat_NivelGravedad
    {
        #region Sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Dat_NivelGravedad _instancia = new Dat_NivelGravedad();
        //privado para evitar la instanciación directa
        public static Dat_NivelGravedad Instancia
        {
            get
            {
                return Dat_NivelGravedad._instancia;
            }
        }
        #endregion Singleton
        #region Metodos
        //////////////////// Listar NivelGravedad
        public List<Ent_NivelGravedad> ListarNivelgravedad()
        {
            SqlConnection cn = null;
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<Ent_NivelGravedad> lista = new List<Ent_NivelGravedad>();
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarNivelgravedad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Ent_NivelGravedad e = new Ent_NivelGravedad();
                    e.NivelgravedadID = Convert.ToInt32(dr["NivelgravedadID"]);
                    e.codigo = dr["codigo"].ToString();
                    e.nombre = dr["nombre"].ToString();
                    e.excesoDesde = Convert.ToDecimal(dr["excesoDesde"]);
                    e.excesoHasta = Convert.ToDecimal(dr["excesoHasta"]);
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
        //////////////////// Insertar NivelGravedad
        public Boolean InsertaNivelgravedad(Ent_NivelGravedad e)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarNivelgravedad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@nombre", e.nombre);
                cmd.Parameters.AddWithValue("@excesoDesde", e.excesoDesde);
                cmd.Parameters.AddWithValue("@excesoHasta", e.excesoHasta);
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
        /////////////////////// Editar NivelGravedad
        public Boolean EditaNivelgravedad(Ent_NivelGravedad e)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarNivelgravedad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NivelgravedadID", e.NivelgravedadID);
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@nombre", e.nombre);
                cmd.Parameters.AddWithValue("@excesoDesde", e.excesoDesde);
                cmd.Parameters.AddWithValue("@excesoHasta", e.excesoHasta);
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
        //////////////////// Deshabilitar NivelGravedad
        public Boolean DeshabilitarNivelgravedad(Ent_NivelGravedad e)
        {
            SqlCommand cmd = null;
            Boolean deshabilita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarNivelgravedad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NivelgravedadID", e.NivelgravedadID);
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
