using CapaEntidad;
using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logComponente3
    {
        #region singleton
        private static readonly logComponente3 _instancia = new logComponente3();
        public static logComponente3 Instancia
        {
            get { return logComponente3._instancia; }
        }
        #endregion singleton

        #region metodos
        ///componentes de un equipo
        public List<entComponente2> ListarComponentePorEquipo(int equipoID)
        {
            return datComponente1.Instancia.ListarComponentePorEquipo(equipoID);
        }
        #endregion metodos
    }
}
