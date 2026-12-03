using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entOperacion
    {
        public int idOperacion { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public int? duracionEstimadaMin { get; set; }
        public Boolean estOperacion { get; set; }
    }
}
