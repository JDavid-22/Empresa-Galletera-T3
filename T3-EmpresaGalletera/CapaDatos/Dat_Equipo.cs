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
    public class Dat_Equipo
    {
        #region Sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Dat_Equipo _instancia = new Dat_Equipo();
        //privado para evitar la instanciación directa
        public static Dat_Equipo Instancia
        {
            get
            {
                return Dat_Equipo._instancia;
            }
        }
        #endregion Singleton

        #region Metodos
        //////////////////// Listar Equipo
        public List<Ent_Equipo> ListarEquipo()
        {
            SqlConnection cn = null;
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<Ent_Equipo> lista = new List<Ent_Equipo>();
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Ent_Equipo e = new Ent_Equipo();
                    e.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    e.codigo = dr["codigo"].ToString();
                    e.nombre = dr["nombre"].ToString();
                    e.tipo = dr["tipo"].ToString();
                    e.ubicacion = dr["ubicacion"].ToString();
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
        //////////////////// Insertar Equipo
        public Boolean InsertaEquipo(Ent_Equipo e)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@nombre", e.nombre);
                cmd.Parameters.AddWithValue("@tipo", e.tipo);
                cmd.Parameters.AddWithValue("@ubicacion", e.ubicacion);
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
        //////////////////// Editar Equipo
        public Boolean EditaEquipo(Ent_Equipo e)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@nombre", e.nombre);
                cmd.Parameters.AddWithValue("@tipo", e.tipo);
                cmd.Parameters.AddWithValue("@ubicacion", e.ubicacion);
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
        //////////////////// Deshabilitar Equipo
        public Boolean DeshabilitarEquipo(Ent_Equipo e)
        {
            SqlCommand cmd = null;
            Boolean deshabilita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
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
