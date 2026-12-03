using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogEquipos
    {
        #region singleton
        private static readonly LogEquipos _instancia = new LogEquipos();
        public static LogEquipos Instancia
        {
            get { return LogEquipos._instancia; }
        }
        #endregion singleton

        #region metodos
        public List<EntEquipos> ListarEquipos()
        {
            return DatEquipos.Instancia.ListarEquipos();
        }

        public List<KeyValuePair<string, int>> FrecuenciaParadas()
        {
            return DatEquipos.Instancia.FrecuenciaParadas();
        }
        #endregion metodos
    }
}