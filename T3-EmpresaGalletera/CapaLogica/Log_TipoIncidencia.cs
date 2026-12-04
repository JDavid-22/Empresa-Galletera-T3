using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class Log_TipoIncidencia
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Log_TipoIncidencia _instancia = new Log_TipoIncidencia();
        //privado para evitar la instanciación directa
        public static Log_TipoIncidencia Instancia
        {
            get
            {
                return Log_TipoIncidencia._instancia;
            }
        }
        #endregion singleton
        #region Metodos
        public List<Ent_TipoIncidencia> ListarTipoincidencia()
        {
            return Dat_TipoIncidencia.Instancia.ListarTipoincidencia();
        }

        public void InsertaTipoincidencia(Ent_TipoIncidencia e)
        {
            Dat_TipoIncidencia.Instancia.InsertaTipoincidencia(e);
        }

        public void EditaTipoincidencia(Ent_TipoIncidencia e)
        {
            Dat_TipoIncidencia.Instancia.EditaTipoincidencia(e);
        }

        public void DeshabilitarTipoincidencia(Ent_TipoIncidencia e)
        {
            Dat_TipoIncidencia.Instancia.DeshabilitarTipoincidencia(e);
        }
        #endregion Metodos
    }
}
