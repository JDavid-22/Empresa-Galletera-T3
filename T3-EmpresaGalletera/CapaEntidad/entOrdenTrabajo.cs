using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entOrdenTrabajo
    {
        public int idOrdenTrabajo { get; set; }
        public int idTipoOrdenTrabajo { get; set; }
        public DateTime fechaProgramada { get; set; }
        public TimeSpan horaInicio { get; set; }
        public TimeSpan horaFin { get; set; }
        public DateTime fechaEmision { get; set; }
        public string estado { get; set; }
    }
}
