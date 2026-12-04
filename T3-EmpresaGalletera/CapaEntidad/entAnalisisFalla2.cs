using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entAnalisisFalla2
    {
        public int AnalisisdeFallasID { get; set; }
        public string CausaRaiz { get; set; }
        public int EquipoID { get; set; }
        public int FrecuenciaParada { get; set; }
        public string NivelRecurrencia { get; set; }

        // Texto que se muestra en el ComboBox cmbAnalisis (no existe en la BD)
        public string Descripcion
        {
            get { return "#" + AnalisisdeFallasID + " - " + CausaRaiz + " (" + NivelRecurrencia + ")"; }
        }
    }
}
