using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entOrdenTrabajoCorrectiva
    {
        public int idOrdenTrabajoCorrectiva { get; set; }
        public int idOrdenTrabajo { get; set; }
        public int idEquipo { get; set; }
        public string motivo { get; set; }
    }
}
