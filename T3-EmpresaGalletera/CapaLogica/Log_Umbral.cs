using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class Log_Umbral
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Log_Umbral _instancia = new Log_Umbral();
        //privado para evitar la instanciación directa
        public static Log_Umbral Instancia
        {
            get
            {
                return Log_Umbral._instancia;
            }
        }
        #endregion singleton
        #region metodos
        public List<Ent_Umbral> ListarUmbral()
        {
            return Dat_Umbral.Instancia.ListarUmbral();
        }

        public void InsertaUmbral(Ent_Umbral e)
        {
            Dat_Umbral.Instancia.InsertaUmbral(e);
        }

        public void EditaUmbral(Ent_Umbral e)
        {
            Dat_Umbral.Instancia.EditaUmbral(e);
        }

        public void DeshabilitarUmbral(Ent_Umbral e)
        {
            Dat_Umbral.Instancia.DeshabilitarUmbral(e);
        }
        #endregion Metodos
    }
}
