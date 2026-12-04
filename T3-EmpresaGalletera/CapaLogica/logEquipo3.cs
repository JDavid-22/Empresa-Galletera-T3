using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public  class logEquipo3
    {
        #region singleton
        private static readonly logEquipo3 _instancia = new logEquipo3();
        public static logEquipo3 Instancia
        {
            get { return logEquipo3._instancia; }
        }
        #endregion singleton

        #region metodos
        ///listado
        public List<entEquipo2> ListarEquipo()
        {
            return datEquipo1.Instancia.ListarEquipo();
        }
        #endregion metodos
    }
}
