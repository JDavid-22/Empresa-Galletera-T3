using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Ent_Incidencia
    {
        public int IncidenciaID { get; set; }
        public int ComponenteID { get; set; }
        public int EquipoID { get; set; }
        public int TipoincidenciaID { get; set; }
        public int NivelgravedadID { get; set; }
        public decimal valorObservado { get; set; }
        public DateTime fechaHoraRegistro { get; set; }
        public string equipo { get; set; }
        public string componente { get; set; }
        public string tipoIncidencia { get; set; }
        public string nivelGravedad { get; set; }
    }
}
