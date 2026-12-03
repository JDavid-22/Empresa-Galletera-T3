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
    public class datOperacion
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly datOperacion _instancia = new datOperacion();
        //privado para evitar la instanciación directa
        public static datOperacion Instancia
        {
            get
            {
                return datOperacion._instancia;
            }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Operaciones (solo activas)
        public List<entOperacion> ListarOperacion()
        {
            SqlCommand cmd = null;
            List<entOperacion> lista = new List<entOperacion>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar(); //singleton
                cmd = new SqlCommand("usp_Operacion_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entOperacion Op = new entOperacion();
                    Op.idOperacion = Convert.ToInt32(dr["OperacionID"]);
                    Op.nombre = dr["nombre"].ToString();
                    Op.descripcion = dr["descripcion"].ToString();
                    if (dr["duracionEstimadaMin"] != DBNull.Value)
                    {
                        Op.duracionEstimadaMin = Convert.ToInt32(dr["duracionEstimadaMin"]);
                    }
                    Op.estOperacion = true;
                    lista.Add(Op);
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

        //// Insertar Operacion
        public Boolean InsertarOperacion(entOperacion Op)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Operacion_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", Op.nombre);
                cmd.Parameters.AddWithValue("@descripcion", (object)Op.descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@duracionEstimadaMin", (object)Op.duracionEstimadaMin ?? DBNull.Value);
                SqlParameter pId = cmd.Parameters.Add("@OperacionID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cn.Open();
                cmd.ExecuteNonQuery();
                Op.idOperacion = Convert.ToInt32(pId.Value);
                inserta = Op.idOperacion > 0;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return inserta;
        }

        //// Editar Operacion
        public Boolean EditarOperacion(entOperacion Op)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Operacion_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OperacionID", Op.idOperacion);
                cmd.Parameters.AddWithValue("@nombre", Op.nombre);
                cmd.Parameters.AddWithValue("@descripcion", (object)Op.descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@duracionEstimadaMin", (object)Op.duracionEstimadaMin ?? DBNull.Value);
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

        //// Inhabilitar Operacion (baja lógica)
        public Boolean DeshabilitarOperacion(entOperacion Op)
        {
            SqlCommand cmd = null;
            Boolean delete = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Operacion_Inhabilitar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OperacionID", Op.idOperacion);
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
