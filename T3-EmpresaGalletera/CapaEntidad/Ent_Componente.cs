
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Ent_Componente
    {
        public int ComponenteID { get; set; }
        public string codigo { get; set; }
        public int EquipoID { get; set; }
        public string nombre { get; set; }
        public string tipo { get; set; }
        public Boolean estado { get; set; }
    }
}
