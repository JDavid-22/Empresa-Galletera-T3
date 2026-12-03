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
    public class datPlanMantenimiento
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly datPlanMantenimiento _instancia = new datPlanMantenimiento();
        //privado para evitar la instanciación directa
        public static datPlanMantenimiento Instancia
        {
            get
            {
                return datPlanMantenimiento._instancia;
            }
        }
        #endregion singleton

        #region metodos
        ////////////////////listado de Planes de Mantenimiento según estado (ej. "Vigente")
        public List<entPlanMantenimiento> ListarPlanPorEstado(string estado)
        {
            SqlCommand cmd = null;
            List<entPlanMantenimiento> lista = new List<entPlanMantenimiento>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar(); //singleton
                cmd = new SqlCommand("usp_PlanMantenimiento_ListarPorEstado", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@estado", estado);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entPlanMantenimiento Plan = new entPlanMantenimiento();
                    Plan.idPlanMantenimiento = Convert.ToInt32(dr["PlanDeMantenimientoID"]);
                    Plan.codigo = dr["codigo"].ToString();
                    Plan.nombre = dr["nombre"].ToString();
                    if (dr["fechaInicio"] != DBNull.Value)
                    {
                        Plan.fechaInicio = Convert.ToDateTime(dr["fechaInicio"]);
                    }
                    if (dr["fechaFin"] != DBNull.Value)
                    {
                        Plan.fechaFin = Convert.ToDateTime(dr["fechaFin"]);
                    }
                    Plan.estado = dr["estado"].ToString();
                    lista.Add(Plan);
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

        ////////////////////operaciones y equipo de un Plan de Mantenimiento
        public List<entDetallePlanMantenimiento> ListarDetallePlan(int idPlanMantenimiento)
        {
            SqlCommand cmd = null;
            List<entDetallePlanMantenimiento> lista = new List<entDetallePlanMantenimiento>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("usp_DetallePlan_ListarPorPlan", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanDeMantenimientoID", idPlanMantenimiento);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entDetallePlanMantenimiento Det = new entDetallePlanMantenimiento();
                    Det.idDetallePlanMantenimiento = Convert.ToInt32(dr["DetallePlanMantenimientoID"]);
                    Det.idPlanMantenimiento = idPlanMantenimiento;
                    Det.idOperacion = Convert.ToInt32(dr["OperacionID"]);
                    Det.operacion = dr["operacion"].ToString();
                    if (dr["duracionEstimadaMin"] != DBNull.Value)
                    {
                        Det.duracionEstimadaMin = Convert.ToInt32(dr["duracionEstimadaMin"]);
                    }
                    Det.idEquipo = Convert.ToInt32(dr["EquipoID"]);
                    Det.codigoEquipo = dr["codigoEquipo"].ToString();
                    Det.equipo = dr["equipo"].ToString();
                    lista.Add(Det);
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
        #endregion metodos

    }
}
