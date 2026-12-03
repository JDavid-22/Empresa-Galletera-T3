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
    public class Dat_Umbral
    {
        #region Sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Dat_Umbral _instancia = new Dat_Umbral();
        //privado para evitar la instanciación directa
        public static Dat_Umbral Instancia
        {
            get
            {
                return Dat_Umbral._instancia;
            }
        }
        #endregion Singleton
        #region Metodos
        //////////////////// Listar Umbral
        public List<Ent_Umbral> ListarUmbral()
        {
            SqlConnection cn = null;
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<Ent_Umbral> lista = new List<Ent_Umbral>();
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarUmbral", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Ent_Umbral e = new Ent_Umbral();
                    e.UmbralID = Convert.ToInt32(dr["UmbralID"]);
                    e.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    e.valorMinimo = Convert.ToDecimal(dr["valorMinimo"]);
                    e.valorMaximo = Convert.ToDecimal(dr["valorMaximo"]);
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
        /////////////////////// Insertar Umbral
        public Boolean InsertaUmbral(Ent_Umbral e)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarUmbral", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@valorMinimo", e.valorMinimo);
                cmd.Parameters.AddWithValue("@valorMaximo", e.valorMaximo);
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
        ////////////////////////// Editar Umbral
        public Boolean EditaUmbral(Ent_Umbral e)
        {
            SqlCommand cmd = null;
            Boolean edita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarUmbral", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UmbralID", e.UmbralID);
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@valorMinimo", e.valorMinimo);
                cmd.Parameters.AddWithValue("@valorMaximo", e.valorMaximo);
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
        /////////////////////// Deshabilitar Umbral
        public Boolean DeshabilitarUmbral(Ent_Umbral e)
        {
            SqlCommand cmd = null;
            Boolean deshabilita = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarUmbral", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UmbralID", e.UmbralID);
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
        /////////////////////// Buscar el umbral de tolerancia de un equipo
        public Ent_Umbral BuscarUmbralEquipo(int equipoID)
        {
            SqlConnection cn = null;
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            Ent_Umbral e = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spBuscarUmbralEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", equipoID);
                cn.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    e = new Ent_Umbral();
                    e.UmbralID = Convert.ToInt32(dr["UmbralID"]);
                    e.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    e.valorMinimo = Convert.ToDecimal(dr["valorMinimo"]);
                    e.valorMaximo = Convert.ToDecimal(dr["valorMaximo"]);
                    e.estado = Convert.ToBoolean(dr["estado"]);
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
            return e;
        }
        #endregion Metodos
        }
}
