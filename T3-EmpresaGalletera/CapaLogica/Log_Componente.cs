using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class Log_Componente
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Log_Componente _instancia = new Log_Componente();
        //privado para evitar la instanciación directa
        public static Log_Componente Instancia
        {
            get
            {
                return Log_Componente._instancia;
            }
        }
        #endregion singleton

        #region metodos

        public List<Ent_Componente> ListarComponente()
        {
            return Dat_Componente.Instancia.ListarComponente();
        }

        public void InsertaComponente(Ent_Componente e)
        {
            Dat_Componente.Instancia.InsertaComponente(e);
        }

        public void EditaComponente(Ent_Componente e)
        {
            Dat_Componente.Instancia.EditaComponente(e);
        }

        public void DeshabilitarComponente(Ent_Componente e)
        {
            Dat_Componente.Instancia.DeshabilitarComponente(e);
        }

        #endregion metodos

    }
}
