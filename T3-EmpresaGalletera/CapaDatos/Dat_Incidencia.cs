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
    public class Dat_Incidencia
    {
        #region Sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Dat_Incidencia _instancia = new Dat_Incidencia();
        //privado para evitar la instanciación directa
        public static Dat_Incidencia Instancia
        {
            get
            {
                return Dat_Incidencia._instancia;
            }
        }
        #endregion Singleton
        #region Metodos
        //////////////////// Registrar la Incidencia
        public Boolean InsertaIncidencia(Ent_Incidencia e)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            SqlConnection cn = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarIncidencia", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ComponenteID", e.ComponenteID);
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@TipoincidenciaID", e.TipoincidenciaID);
                cmd.Parameters.AddWithValue("@NivelgravedadID", e.NivelgravedadID);
                cmd.Parameters.AddWithValue("@valorObservado", e.valorObservado);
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
        #endregion Metodos
    }
}
