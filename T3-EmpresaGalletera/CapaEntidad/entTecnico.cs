using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entTecnico
    {
        public int idTecnico { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string dni { get; set; }
        public string especialidad { get; set; }
        public string telefono { get; set; }
        public Boolean estTecnico { get; set; }
        public string nombreCompleto
        {
            get { return nombres + " " + apellidos; }
        }
    }
}
