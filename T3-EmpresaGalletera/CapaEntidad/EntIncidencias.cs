using System;

namespace CapaEntidad
{
    public class EntIncidencias
    {
        public int IncidenciasID { get; set; }
        public DateTime FechaHora { get; set; }
        public string Reportante { get; set; }
        public string Descripcion { get; set; }
        public string Prioridad { get; set; }
        public string ImpactoProduccion { get; set; }
        public string Estado { get; set; }
        public int EquiposID { get; set; }   
        public string NombreEquipo { get; set; }
        public override string ToString()
        {
            return FechaHora.ToString("dd/MM/yyyy") + " | " + NombreEquipo + " | " + Descripcion;
        }
    }
}