using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetalleOrdenTrabajo
    {
        public int idDetalleOrdenTrabajo { get; set; }
        public int idOrdenTrabajo { get; set; }
        public int idOperacion { get; set; }
        public string observacion { get; set; }
    }
}
