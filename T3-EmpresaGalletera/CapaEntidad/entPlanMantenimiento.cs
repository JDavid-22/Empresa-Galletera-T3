using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPlanMantenimiento
    {
        public int idPlanMantenimiento { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public DateTime? fechaInicio { get; set; }
        public DateTime? fechaFin { get; set; }
        public string estado { get; set; }
    }
}
