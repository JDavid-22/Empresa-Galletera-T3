using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetallePlanMantenimiento
    {
        public int idDetallePlanMantenimiento { get; set; }
        public int idPlanMantenimiento { get; set; }
        public int idOperacion { get; set; }
        public int idEquipo { get; set; }
        public string operacion { get; set; }
        public int? duracionEstimadaMin { get; set; }
        public string codigoEquipo { get; set; }
        public string equipo { get; set; }
    }
}
