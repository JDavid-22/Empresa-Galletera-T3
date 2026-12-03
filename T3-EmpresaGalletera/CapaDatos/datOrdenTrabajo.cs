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
    public class datOrdenTrabajo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly datOrdenTrabajo _instancia = new datOrdenTrabajo();
        //privado para evitar la instanciación directa
        public static datOrdenTrabajo Instancia
        {
            get
            {
                return datOrdenTrabajo._instancia;
            }
        }
        #endregion singleton

        #region metodos

        //// Registrar Orden de Trabajo PREVENTIVA
        //// Todo en una sola conexión y una sola transacción: si algo falla, no se registra nada.
        //// Devuelve el idOrdenTrabajo generado.
        public int RegistrarOrdenPreventiva(entOrdenTrabajo ot, entOrdenTrabajoPreventiva pre, List<entTecnicoOrdenTrabajo> tecnicos)
        {
            SqlConnection cn = null;
            SqlTransaction tx = null;
            int idOrden = 0;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cn.Open();
                tx = cn.BeginTransaction();

                SqlCommand cmd = new SqlCommand("usp_OrdenTrabajo_RegistrarPreventiva", cn, tx);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoOrdenTrabajoID", ot.idTipoOrdenTrabajo);
                cmd.Parameters.AddWithValue("@PlanDeMantenimientoID", pre.idPlanMantenimiento);
                cmd.Parameters.AddWithValue("@fechaProgramada", ot.fechaProgramada.Date);
                cmd.Parameters.AddWithValue("@horaInicio", ot.horaInicio);
                cmd.Parameters.AddWithValue("@horaFin", ot.horaFin);
                SqlParameter pId = cmd.Parameters.Add("@OrdenDeTrabajoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                idOrden = Convert.ToInt32(pId.Value);

                foreach (entTecnicoOrdenTrabajo t in tecnicos)
                {
                    AsignarTecnico(cn, tx, idOrden, t.idTecnico);
                }

                tx.Commit();
                ot.idOrdenTrabajo = idOrden;
            }
            catch (Exception e)
            {
                Revertir(tx);
                throw e;
            }
            finally
            {
                if (cn != null && cn.State == ConnectionState.Open) cn.Close();
            }
            return idOrden;
        }

        //// Registrar Orden de Trabajo CORRECTIVA
        //// Devuelve el idOrdenTrabajo generado.
        public int RegistrarOrdenCorrectiva(entOrdenTrabajo ot, entOrdenTrabajoCorrectiva cor, List<entDetalleOrdenTrabajo> operaciones, List<entTecnicoOrdenTrabajo> tecnicos)
        {
            SqlConnection cn = null;
            SqlTransaction tx = null;
            int idOrden = 0;
            try
            {
                cn = Conexion.Instancia.Conectar();
                cn.Open();
                tx = cn.BeginTransaction();

                SqlCommand cmd = new SqlCommand("usp_OrdenTrabajo_RegistrarCorrectiva", cn, tx);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoOrdenTrabajoID", ot.idTipoOrdenTrabajo);
                cmd.Parameters.AddWithValue("@EquipoID", cor.idEquipo);
                cmd.Parameters.AddWithValue("@motivo", cor.motivo);
                cmd.Parameters.AddWithValue("@fechaProgramada", ot.fechaProgramada.Date);
                cmd.Parameters.AddWithValue("@horaInicio", ot.horaInicio);
                cmd.Parameters.AddWithValue("@horaFin", ot.horaFin);
                SqlParameter pId = cmd.Parameters.Add("@OrdenDeTrabajoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                idOrden = Convert.ToInt32(pId.Value);

                foreach (entDetalleOrdenTrabajo d in operaciones)
                {
                    AgregarOperacion(cn, tx, idOrden, d.idOperacion, d.observacion);
                }

                foreach (entTecnicoOrdenTrabajo t in tecnicos)
                {
                    AsignarTecnico(cn, tx, idOrden, t.idTecnico);
                }

                tx.Commit();
                ot.idOrdenTrabajo = idOrden;
            }
            catch (Exception e)
            {
                Revertir(tx);
                throw e;
            }
            finally
            {
                if (cn != null && cn.State == ConnectionState.Open) cn.Close();
            }
            return idOrden;
        }
        #endregion metodos

        #region privados
        //// Agrega una operación a la OT (usa la conexión y transacción en curso)
        private void AgregarOperacion(SqlConnection cn, SqlTransaction tx, int idOrden, int idOperacion, string observacion)
        {
            SqlCommand cmd = new SqlCommand("usp_DetalleOrdenTrabajo_Agregar", cn, tx);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OrdenDeTrabajoID", idOrden);
            cmd.Parameters.AddWithValue("@OperacionID", idOperacion);
            cmd.Parameters.AddWithValue("@observacion", (object)observacion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        //// Asigna un técnico a la OT; el procedimiento verifica el cruce de horario
        private void AsignarTecnico(SqlConnection cn, SqlTransaction tx, int idOrden, int idTecnico)
        {
            SqlCommand cmd = new SqlCommand("usp_TecnicoOrdenTrabajo_Asignar", cn, tx);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OrdenDeTrabajoID", idOrden);
            cmd.Parameters.AddWithValue("@TecnicoID", idTecnico);
            cmd.ExecuteNonQuery();
        }

        private void Revertir(SqlTransaction tx)
        {
            try
            {
                if (tx != null && tx.Connection != null) tx.Rollback();
            }
            catch (Exception)
            {
                // la transacción ya pudo haberse cerrado en el servidor
            }
        }
        #endregion privados

    }
}
