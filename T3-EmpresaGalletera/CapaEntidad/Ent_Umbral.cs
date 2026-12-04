using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Ent_Umbral
    {
        public int UmbralID { get; set; }
        public int EquipoID { get; set; }
        public decimal valorMinimo { get; set; }
        public decimal valorMaximo { get; set; }
        public Boolean estado { get; set; }
    }
}
