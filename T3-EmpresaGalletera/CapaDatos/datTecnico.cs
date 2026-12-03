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
    public class datTecnico
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly datTecnico _instancia = new datTecnico();
        //privado para evitar la instanciación directa
        public static datTecnico Instancia
        {
            get
            {
                return datTecnico._instancia;
            }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Técnicos (solo activos)
        public List<entTecnico> ListarTecnico()
        {
            SqlCommand cmd = null;
            List<entTecnico> lista = new List<entTecnico>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar(); //singleton
                cmd = new SqlCommand("usp_Tecnico_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(MapearTecnico(dr));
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

        ////////////////////listado de especialidades (para el combo)
        public List<string> ListarEspecialidades()
        {
            SqlCommand cmd = null;
            List<string> lista = new List<string>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Tecnico_ListarEspecialidades", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(dr["especialidad"].ToString());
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

        ////////////////////listado de técnicos activos según especialidad
        public List<entTecnico> ListarTecnicoPorEspecialidad(string especialidad)
        {
            SqlCommand cmd = null;
            List<entTecnico> lista = new List<entTecnico>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Tecnico_ListarPorEspecialidad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@especialidad", especialidad);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(MapearTecnico(dr));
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

        //// Verificar disponibilidad del técnico (true = libre, false = cruce de horario)
        public Boolean VerificarDisponibilidadTecnico(int idTecnico, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            SqlCommand cmd = null;
            Boolean disponible = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Tecnico_VerificarDisponibilidad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", idTecnico);
                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                cmd.Parameters.AddWithValue("@horaInicio", horaInicio);
                cmd.Parameters.AddWithValue("@horaFin", horaFin);
                SqlParameter pDisp = cmd.Parameters.Add("@Disponible", SqlDbType.Bit);
                pDisp.Direction = ParameterDirection.Output;
                cn.Open();
                cmd.ExecuteNonQuery();
                disponible = Convert.ToBoolean(pDisp.Value);
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return disponible;
        }

        //// Insertar Técnico
        public Boolean InsertarTecnico(entTecnico Tec)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Tecnico_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombres", Tec.nombres);
                cmd.Parameters.AddWithValue("@apellidos", Tec.apellidos);
                cmd.Parameters.AddWithValue("@dni", Tec.dni);
                cmd.Parameters.AddWithValue("@especialidad", Tec.especialidad);
                cmd.Parameters.AddWithValue("@telefono", (object)Tec.telefono ?? DBNull.Value);
                SqlParameter pId = cmd.Parameters.Add("@TecnicoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cn.Open();
                cmd.ExecuteNonQuery();
                Tec.idTecnico = Convert.ToInt32(pId.Value);
                inserta = Tec.idTecnico > 0;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }
            return inserta;
        }

        //// Editar Técnico
        public Boolean EditarTecnico(entTecnico Tec)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Tecnico_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", Tec.idTecnico);
                cmd.Parameters.AddWithValue("@nombres", Tec.nombres);
                cmd.Parameters.AddWithValue("@apellidos", Tec.apellidos);
                cmd.Parameters.AddWithValue("@dni", Tec.dni);
                cmd.Parameters.AddWithValue("@especialidad", Tec.especialidad);
                cmd.Parameters.AddWithValue("@telefono", (object)Tec.telefono ?? DBNull.Value);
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

        //// Inhabilitar Técnico (baja lógica)
        public Boolean DeshabilitarTecnico(entTecnico Tec)
        {
            SqlCommand cmd = null;
            Boolean delete = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_Tecnico_Inhabilitar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", Tec.idTecnico);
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

        //// Convierte una fila del reader en entTecnico
        private entTecnico MapearTecnico(SqlDataReader dr)
        {
            entTecnico Tec = new entTecnico();
            Tec.idTecnico = Convert.ToInt32(dr["TecnicoID"]);
            Tec.nombres = dr["nombres"].ToString();
            Tec.apellidos = dr["apellidos"].ToString();
            Tec.dni = dr["dni"].ToString();
            Tec.especialidad = dr["especialidad"].ToString();
            Tec.telefono = dr["telefono"].ToString();
            Tec.estTecnico = true;
            return Tec;
        }
        #endregion metodos
    }
}
