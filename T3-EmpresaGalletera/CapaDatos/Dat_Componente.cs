using CapaDatos;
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
    public class Dat_Componente
    {
        #region Sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Dat_Componente _instancia = new Dat_Componente();
        //privado para evitar la instanciación directa
        public static Dat_Componente Instancia
        {
            get
            {
                return Dat_Componente._instancia;
            }
        }
        #endregion Singleton

        #region Metodos
        //////////////////// Listar Componente
        public List<Ent_Componente> ListarComponente()
        {
            SqlConnection cn = null;
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<Ent_Componente> lista = new List<Ent_Componente>();
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarComponente", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Ent_Componente e = new Ent_Componente();
                    e.ComponenteID = Convert.ToInt32(dr["ComponenteID"]);
                    e.codigo = dr["codigo"].ToString();
                    e.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    e.nombre = dr["nombre"].ToString();
                    e.tipo = dr["tipo"].ToString();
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

        //////////////////// Insertar Componente
        public Boolean InsertaComponente(Ent_Componente e)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarComponente", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@nombre", e.nombre);
                cmd.Parameters.AddWithValue("@tipo", e.tipo);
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

        //////////////////// Editar Componente
        public Boolean EditaComponente(Ent_Componente e)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarComponente", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ComponenteID", e.ComponenteID);
                cmd.Parameters.AddWithValue("@codigo", e.codigo);
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@nombre", e.nombre);
                cmd.Parameters.AddWithValue("@tipo", e.tipo);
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

        //////////////////// Deshabilitar Componente
        public Boolean DeshabilitarComponente(Ent_Componente e)
        {
            SqlCommand cmd = null;
            Boolean deshabilita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarComponente", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ComponenteID", e.ComponenteID);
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
