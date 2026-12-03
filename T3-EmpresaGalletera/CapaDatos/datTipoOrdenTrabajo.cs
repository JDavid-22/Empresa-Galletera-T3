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
    public class datTipoOrdenTrabajo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly datTipoOrdenTrabajo _instancia = new datTipoOrdenTrabajo();
        //privado para evitar la instanciación directa
        public static datTipoOrdenTrabajo Instancia
        {
            get
            {
                return datTipoOrdenTrabajo._instancia;
            }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Tipos de Orden de Trabajo (solo activos)
        public List<entTipoOrdenTrabajo> ListarTipoOrdenTrabajo()
        {
            SqlCommand cmd = null;
            List<entTipoOrdenTrabajo> lista = new List<entTipoOrdenTrabajo>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar(); //singleton
                cmd = new SqlCommand("usp_TipoOrdenTrabajo_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entTipoOrdenTrabajo Tipo = new entTipoOrdenTrabajo();
                    Tipo.idTipoOrdenTrabajo = Convert.ToInt32(dr["TipoOrdenTrabajoID"]);
                    Tipo.nombre = dr["nombre"].ToString();
                    Tipo.descripcion = dr["descripcion"].ToString();
                    Tipo.estTipoOrdenTrabajo = true;
                    lista.Add(Tipo);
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

        //// Insertar Tipo de Orden de Trabajo
        public Boolean InsertarTipoOrdenTrabajo(entTipoOrdenTrabajo Tipo)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_TipoOrdenTrabajo_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", Tipo.nombre);
                cmd.Parameters.AddWithValue("@descripcion", (object)Tipo.descripcion ?? DBNull.Value);
                SqlParameter pId = cmd.Parameters.Add("@TipoOrdenTrabajoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cn.Open();
                cmd.ExecuteNonQuery();
                Tipo.idTipoOrdenTrabajo = Convert.ToInt32(pId.Value);
                inserta = Tipo.idTipoOrdenTrabajo > 0;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return inserta;
        }

        //// Editar Tipo de Orden de Trabajo
        public Boolean EditarTipoOrdenTrabajo(entTipoOrdenTrabajo Tipo)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_TipoOrdenTrabajo_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoOrdenTrabajoID", Tipo.idTipoOrdenTrabajo);
                cmd.Parameters.AddWithValue("@nombre", Tipo.nombre);
                cmd.Parameters.AddWithValue("@descripcion", (object)Tipo.descripcion ?? DBNull.Value);
                cn.Open();
                cmd.ExecuteNonQuery();
                edita = true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return edita;
        }

        //// Inhabilitar Tipo de Orden de Trabajo (baja lógica)
        public Boolean DeshabilitarTipoOrdenTrabajo(entTipoOrdenTrabajo Tipo)
        {
            SqlCommand cmd = null;
            Boolean delete = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_TipoOrdenTrabajo_Inhabilitar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoOrdenTrabajoID", Tipo.idTipoOrdenTrabajo);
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
