using System;
using System.Collections.Generic;

namespace CapaEntidad
{
    public class EntAnalisisFallas
    {
        public int AnalisisDeFallasID { get; set; }
        public DateTime FechaAnalisis { get; set; }
        public string Responsable { get; set; }
        public string Descripcion { get; set; }
        public string CausaRaiz { get; set; }
        public int FrecuenciaFalla { get; set; }
        public string NivelRecurrencia { get; set; }
        public string ResultadoAnalisis { get; set; }
        public int UmbralRecurrencia { get; set; }
        public string Estado { get; set; }

        public List<EntEquipos> EquiposAfectados { get; set; } = new List<EntEquipos>();
        public List<EntIncidencias> IncidenciasRelacionadas { get; set; } = new List<EntIncidencias>();
    }
}