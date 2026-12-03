using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entOrdenTrabajoPreventiva
    {
        public int idOrdenTrabajoPreventiva { get; set; }
        public int idOrdenTrabajo { get; set; }
        public int idPlanMantenimiento { get; set; }
    }
}
