using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPlanMantenimiento2
    {
        public int PlandeMantenimientoID { get; set; }
        public int AnalisisdeFallasID { get; set; }
        public int EquipoID { get; set; }
        public string Prioridad { get; set; }
        public DateTime FechaRegistro { get; set; }

        // El plan se graba junto con sus acciones y observaciones
        public List<entPlanComponente2> Acciones { get; set; }
        public List<entObservacionAjuste2> Observaciones { get; set; }

        public entPlanMantenimiento2()
        {
            Acciones = new List<entPlanComponente2>();
            Observaciones = new List<entObservacionAjuste2>();
        }
    }
}
