using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatAnalisisFallas
    {
        #region singleton
        private static readonly DatAnalisisFallas _instancia = new DatAnalisisFallas();
        public static DatAnalisisFallas Instancia
        {
            get { return DatAnalisisFallas._instancia; }
        }
        #endregion singleton

        #region metodos
        public List<EntAnalisisFallas> ListarAnalisis()
        {
            List<EntAnalisisFallas> lista = new List<EntAnalisisFallas>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT AnalisisDeFallasID, FechaAnalisis, Responsable, Descripcion,
                             CausaRaiz, FrecuenciaFalla, NivelRecurrencia,
                             ResultadoAnalisis, UmbralRecurrencia, Estado
                      FROM AnalisisDeFallas ORDER BY FechaAnalisis DESC", cn);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new EntAnalisisFallas
                        {
                            AnalisisDeFallasID = Convert.ToInt32(dr["AnalisisDeFallasID"]),
                            FechaAnalisis = Convert.ToDateTime(dr["FechaAnalisis"]),
                            Responsable = dr["Responsable"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            CausaRaiz = dr["CausaRaiz"].ToString(),
                            FrecuenciaFalla = Convert.ToInt32(dr["FrecuenciaFalla"]),
                            NivelRecurrencia = dr["NivelRecurrencia"].ToString(),
                            ResultadoAnalisis = dr["ResultadoAnalisis"].ToString(),
                            UmbralRecurrencia = Convert.ToInt32(dr["UmbralRecurrencia"]),
                            Estado = dr["Estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        // Guarda el análisis y sus 2 listas; si algo falla, no se guarda nada
        public int InsertarAnalisis(EntAnalisisFallas a)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                SqlTransaction tx = cn.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO AnalisisDeFallas
                            (FechaAnalisis, Reponsable, Descripcion, CausaRaiz,
                             FrecuenciaFalla, NivelRecurrencia, ResultadoAnalisis,
                             UmbralRecurrencia, Estado)
                          VALUES
                            (@fecha, @resp, @desc, @causa,
                             @frec, @nivel, @result, @umbral, @estado);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx);

                    cmd.Parameters.AddWithValue("@fecha", a.FechaAnalisis);
                    cmd.Parameters.AddWithValue("@resp", a.Responsable);
                    cmd.Parameters.AddWithValue("@desc", a.Descripcion);
                    cmd.Parameters.AddWithValue("@causa", (object)a.CausaRaiz ?? "");
                    cmd.Parameters.AddWithValue("@frec", a.FrecuenciaFalla);
                    cmd.Parameters.AddWithValue("@nivel", a.NivelRecurrencia);
                    cmd.Parameters.AddWithValue("@result", a.ResultadoAnalisis);
                    cmd.Parameters.AddWithValue("@umbral", a.UmbralRecurrencia);
                    cmd.Parameters.AddWithValue("@estado", a.Estado);

                    int idNuevo = Convert.ToInt32(cmd.ExecuteScalar());

                    foreach (EntEquipos eq in a.EquiposAfectados)
                    {
                        SqlCommand c1 = new SqlCommand(
                            @"INSERT INTO [EquiposAnalisis de fallas] (AnalisisDeFallasID, EquiposID)
                              VALUES (@a, @e)", cn, tx);
                        c1.Parameters.AddWithValue("@a", idNuevo);
                        c1.Parameters.AddWithValue("@e", eq.EquiposID);
                        c1.ExecuteNonQuery();
                    }

                    foreach (EntIncidencias inc in a.IncidenciasRelacionadas)
                    {
                        SqlCommand c2 = new SqlCommand(
                            @"INSERT INTO [IncidenciasAnalisis de fallas] (AnalisisDeFallasID, IncidenciasID)
                              VALUES (@a, @i)", cn, tx);
                        c2.Parameters.AddWithValue("@a", idNuevo);
                        c2.Parameters.AddWithValue("@i", inc.IncidenciasID);
                        c2.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return idNuevo;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
        #endregion metodos
    }
}