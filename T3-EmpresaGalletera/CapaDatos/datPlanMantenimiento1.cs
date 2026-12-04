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
    public class datPlanMantenimiento1
    {
        #region singleton
        private static readonly datPlanMantenimiento1 _instancia = new datPlanMantenimiento1();
        public static datPlanMantenimiento1 Instancia
        {
            get { return datPlanMantenimiento1._instancia; }
        }
        #endregion singleton

        #region metodos
        /////////////////////////InsertaPlan
        // Graba el plan + sus acciones por componente + sus observaciones
        // dentro de UNA transacción: o se guarda todo o no se guarda nada.
        public int InsertarPlan(entPlanMantenimiento2 plan)
        {
            SqlConnection cn = null;
            SqlTransaction tx = null;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cn.Open();
                tx = cn.BeginTransaction();

                // 1) Cabecera del plan
                SqlCommand cmd = new SqlCommand("spInsertarPlan", cn, tx);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AnalisisdeFallasID", plan.AnalisisdeFallasID);
                cmd.Parameters.AddWithValue("@EquipoID", plan.EquipoID);
                cmd.Parameters.AddWithValue("@Prioridad", plan.Prioridad);
                cmd.Parameters.Add("@FechaRegistro", SqlDbType.Date).Value = plan.FechaRegistro.Date;
                SqlParameter pId = new SqlParameter("@PlandeMantenimientoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pId);
                cmd.ExecuteNonQuery();
                int idPlan = Convert.ToInt32(pId.Value);

                // 2) Acciones preventivas por componente
                foreach (entPlanComponente2 a in plan.Acciones)
                {
                    SqlCommand cmdA = new SqlCommand("spInsertarPlanComponente", cn, tx);
                    cmdA.CommandType = CommandType.StoredProcedure;
                    cmdA.Parameters.AddWithValue("@PlanDemantenimientoID", idPlan);
                    cmdA.Parameters.AddWithValue("@ComponenteID", a.ComponenteID);
                    cmdA.Parameters.AddWithValue("@AccionPreventiva", a.AccionPreventiva);
                    // decimal(5,2): se define precisión y escala para que no redondee
                    SqlParameter pT = new SqlParameter("@TiempoParadaHoras", SqlDbType.Decimal);
                    pT.Precision = 5;
                    pT.Scale = 2;
                    pT.Value = a.TiempoParadaHoras;
                    cmdA.Parameters.Add(pT);
                    cmdA.ExecuteNonQuery();
                }

                // 3) Observaciones de ajustes
                foreach (entObservacionAjuste2 o in plan.Observaciones)
                {
                    SqlCommand cmdO = new SqlCommand("spInsertarObservacion", cn, tx);
                    cmdO.CommandType = CommandType.StoredProcedure;
                    cmdO.Parameters.AddWithValue("@PlandeMantenimientoID", idPlan);
                    cmdO.Parameters.AddWithValue("@Descripcion", o.Descripcion);
                    cmdO.ExecuteNonQuery();
                }

                tx.Commit();
                return idPlan;
            }
            catch (Exception e)
            {
                if (tx != null) tx.Rollback();
                throw e;
            }
            finally
            {
                if (cn != null) cn.Close();
            }
        }

        ////////////////////listado de planes registrados
        public List<entPlanResumen2> ListarPlan()
        {
            SqlCommand cmd = null;
            List<entPlanResumen2> lista = new List<entPlanResumen2>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarPlan", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entPlanResumen2 p = new entPlanResumen2();
                    p.PlandeMantenimientoID = Convert.ToInt32(dr["PlandeMantenimientoID"]);
                    p.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                    p.Prioridad = dr["Prioridad"].ToString();
                    p.Equipo = dr["Equipo"].ToString();
                    p.CausaRaiz = dr["CausaRaiz"].ToString();
                    p.CantidadAcciones = Convert.ToInt32(dr["CantidadAcciones"]);
                    p.TotalParadaHoras = Convert.ToDecimal(dr["TotalParadaHoras"]);
                    lista.Add(p);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (cmd != null) cmd.Connection.Close();
            }
            return lista;
        }
        #endregion metodos
    }
}
