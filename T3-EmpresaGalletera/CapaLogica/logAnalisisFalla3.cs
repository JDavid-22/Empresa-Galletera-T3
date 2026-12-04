using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logAnalisisFalla3
    {
        #region singleton
        private static readonly logAnalisisFalla3 _instancia = new logAnalisisFalla3();
        public static logAnalisisFalla3 Instancia
        {
            get { return logAnalisisFalla3._instancia; }
        }
        #endregion singleton

        #region metodos
        ///listado
        public List<entAnalisisFalla2> ListarAnalisisFalla()
        {
            return datAnalisisFalla1.Instancia.ListarAnalisisFalla1();
        }
        #endregion metodos
    }
}
