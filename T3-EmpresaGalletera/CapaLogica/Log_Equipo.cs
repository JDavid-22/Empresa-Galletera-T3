using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class Log_Equipo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Log_Equipo _instancia = new Log_Equipo();
        //privado para evitar la instanciación directa
        public static Log_Equipo Instancia
        {
            get
            {
                return Log_Equipo._instancia;
            }
        }
        #endregion singleton

        #region metodos
        public List<Ent_Equipo> ListarEquipo()
        {
            return Dat_Equipo.Instancia.ListarEquipo();
        }

        public void InsertaEquipo(Ent_Equipo e)
        {
            Dat_Equipo.Instancia.InsertaEquipo(e);
        }

        public void EditaEquipo(Ent_Equipo e)
        {
            Dat_Equipo.Instancia.EditaEquipo(e);
        }

        public void DeshabilitarEquipo(Ent_Equipo e)
        {
            Dat_Equipo.Instancia.DeshabilitarEquipo(e);
        }
        #endregion metodos

    }
}
