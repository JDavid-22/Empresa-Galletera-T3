using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatIncidencias
    {
        #region singleton
        private static readonly DatIncidencias _instancia = new DatIncidencias();
        public static DatIncidencias Instancia
        {
            get { return DatIncidencias._instancia; }
        }
        #endregion singleton

        #region metodos
        public List<EntIncidencias> ListarIncidencias()
        {
            List<EntIncidencias> lista = new List<EntIncidencias>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT i.IncidenciasID, i.FechaHora, i.Reportante, i.Descripcion,
                     i.Prioridad, i.ImpactoProduccion, i.Estado,
                     i.EquiposID, e.nombre AS NombreEquipo
              FROM Incidencias i
              LEFT JOIN Equipos e ON e.EquiposID = i.EquiposID
              ORDER BY i.FechaHora DESC", cn);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new EntIncidencias
                        {
                            IncidenciasID = Convert.ToInt32(dr["IncidenciasID"]),
                            FechaHora = Convert.ToDateTime(dr["FechaHora"]),
                            Reportante = dr["Reportante"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            Prioridad = dr["Prioridad"].ToString(),
                            ImpactoProduccion = dr["ImpactoProduccion"].ToString(),
                            Estado = dr["Estado"].ToString(),
                            EquiposID = dr["EquiposID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["EquiposID"]),
                            NombreEquipo = dr["NombreEquipo"].ToString()
                        });
                    }
                }
            }
            return lista;
        }
        #endregion metodos
    }
}