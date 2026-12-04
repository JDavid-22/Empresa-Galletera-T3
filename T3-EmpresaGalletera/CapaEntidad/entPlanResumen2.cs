using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPlanResumen2
    {
        public int PlandeMantenimientoID { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Prioridad { get; set; }
        public string Equipo { get; set; }
        public string CausaRaiz { get; set; }
        public int CantidadAcciones { get; set; }
        public decimal TotalParadaHoras { get; set; }
    }
}
