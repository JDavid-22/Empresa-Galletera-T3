using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;
using System.Linq;

namespace CapaLogica
{
    public class LogIncidencias
    {
        #region singleton
        private static readonly LogIncidencias _instancia = new LogIncidencias();
        public static LogIncidencias Instancia
        {
            get { return LogIncidencias._instancia; }
        }
        #endregion singleton

        #region metodos
        public List<EntIncidencias> ListarIncidencias()
        {
            return DatIncidencias.Instancia.ListarIncidencias();
        }

        public List<EntIncidencias> ListarPorEquipo(int equiposID)
        {
            return ListarIncidencias()
                .Where(i => i.EquiposID == equiposID)
                .ToList();
        }
        #endregion metodos
    }
}
    