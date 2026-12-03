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
    public class datEquipo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly datEquipo _instancia = new datEquipo();
        //privado para evitar la instanciación directa
        public static datEquipo Instancia
        {
            get
            {
                return datEquipo._instancia;
            }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Equipos (solo activos)
        public List<entEquipo> ListarEquipo()
        {
            SqlCommand cmd = null;
            List<entEquipo> lista = new List<entEquipo>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar(); //singleton
                cmd = new SqlCommand("usp_Equipo_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entEquipo Eq = new entEquipo();
                    Eq.idEquipo = Convert.ToInt32(dr["EquipoID"]);
                    Eq.codigo = dr["codigo"].ToString();
                    Eq.nombre = dr["nombre"].ToString();
                    Eq.marca = dr["marca"].ToString();
                    Eq.modelo = dr["modelo"].ToString();
                    Eq.ubicacion = dr["ubicacion"].ToString();
                    Eq.estEquipo = true;
                    lista.Add(Eq);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return lista;
        }

        //// Insertar Equipo
        public Boolean InsertarEquipo(entEquipo Eq)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Equipo_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", Eq.codigo);
                cmd.Parameters.AddWithValue("@nombre", Eq.nombre);
                cmd.Parameters.AddWithValue("@marca", (object)Eq.marca ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@modelo", (object)Eq.modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ubicacion", (object)Eq.ubicacion ?? DBNull.Value);
                SqlParameter pId = cmd.Parameters.Add("@EquipoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cn.Open();
                cmd.ExecuteNonQuery();
                Eq.idEquipo = Convert.ToInt32(pId.Value);
                inserta = Eq.idEquipo > 0;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return inserta;
        }

        //// Editar Equipo
        public Boolean EditarEquipo(entEquipo Eq)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Equipo_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", Eq.idEquipo);
                cmd.Parameters.AddWithValue("@codigo", Eq.codigo);
                cmd.Parameters.AddWithValue("@nombre", Eq.nombre);
                cmd.Parameters.AddWithValue("@marca", (object)Eq.marca ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@modelo", (object)Eq.modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ubicacion", (object)Eq.ubicacion ?? DBNull.Value);
                cn.Open();
                cmd.ExecuteNonQuery();
                edita = true; // si el equipo no existe, el procedimiento lanza error
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return edita;
        }

        //// Inhabilitar Equipo (baja lógica)
        public Boolean DeshabilitarEquipo(entEquipo Eq)
        {
            SqlCommand cmd = null;
            Boolean delete = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Equipo_Inhabilitar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", Eq.idEquipo);
                cn.Open();
                cmd.ExecuteNonQuery();
                delete = true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return delete;
        }
        #endregion metodos
    }
}
