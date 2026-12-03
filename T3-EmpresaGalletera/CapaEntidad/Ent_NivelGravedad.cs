using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Ent_NivelGravedad
    {
        public int NivelgravedadID { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public decimal excesoDesde { get; set; }
        public decimal excesoHasta { get; set; }
        public Boolean estado { get; set; }
    }
}
