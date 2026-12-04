using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatEquipos
    {
        #region singleton
        private static readonly DatEquipos _instancia = new DatEquipos();
        public static DatEquipos Instancia
        {
            get { return DatEquipos._instancia; }
        }
        #endregion singleton

        #region metodos
        public List<EntEquipos> ListarEquipos()
        {
            List<EntEquipos> lista = new List<EntEquipos>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT EquiposID, codigo, nombre, tipo, ubicacion, estado,
                             Marca, Modelo, NumeroSerie
                      FROM Equipos ORDER BY nombre", cn);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new EntEquipos
                        {
                            EquiposID = Convert.ToInt32(dr["EquiposID"]),
                            codigo = dr["codigo"].ToString(),
                            nombre = dr["nombre"].ToString(),
                            tipo = dr["tipo"].ToString(),
                            ubicacion = dr["ubicacion"].ToString(),
                            estado = dr["estado"].ToString(),
                            Marca = dr["Marca"].ToString(),
                            Modelo = dr["Modelo"].ToString(),
                            NumeroSerie = dr["NumeroSerie"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        // Para "Frecuencia de paradas": cuántas incidencias ha tenido cada equipo
        public List<KeyValuePair<string, int>> FrecuenciaParadas()
        {
            List<KeyValuePair<string, int>> lista = new List<KeyValuePair<string, int>>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT e.nombre, COUNT(DISTINCT ia.IncidenciasID) AS veces
                      FROM Equipos e
                      INNER JOIN [EquiposAnalisis de fallas] ea ON ea.EquiposID = e.EquiposID
                      INNER JOIN [IncidenciasAnalisis de fallas] ia
                              ON ia.AnalisisDeFallasID = ea.AnalisisDeFallasID
                      GROUP BY e.nombre
                      ORDER BY veces DESC", cn);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new KeyValuePair<string, int>(
                            dr["nombre"].ToString(), Convert.ToInt32(dr["veces"])));
                    }
                }
            }
            return lista;
        }
        #endregion metodos
    }
}