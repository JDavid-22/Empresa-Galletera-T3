using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class Log_NivelGravedad
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Log_NivelGravedad _instancia = new Log_NivelGravedad();
        //privado para evitar la instanciación directa
        public static Log_NivelGravedad Instancia
        {
            get
            {
                return Log_NivelGravedad._instancia;
            }
        }
        #endregion singleton

        #region metodos
        public List<Ent_NivelGravedad> ListarNivelgravedad()
        {
            return Dat_NivelGravedad.Instancia.ListarNivelgravedad();
        }

        public void InsertaNivelgravedad(Ent_NivelGravedad e)
        {
            Dat_NivelGravedad.Instancia.InsertaNivelgravedad(e);
        }

        public void EditaNivelgravedad(Ent_NivelGravedad e)
        {
            Dat_NivelGravedad.Instancia.EditaNivelgravedad(e);
        }

        public void DeshabilitarNivelgravedad(Ent_NivelGravedad e)
        {
            Dat_NivelGravedad.Instancia.DeshabilitarNivelgravedad(e);
        }
        #endregion metodos
    }
}
