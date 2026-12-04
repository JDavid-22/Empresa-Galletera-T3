using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class Log_Incidencia
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly Log_Incidencia _instancia = new Log_Incidencia();
        //privado para evitar la instanciación directa
        public static Log_Incidencia Instancia
        {
            get
            {
                return Log_Incidencia._instancia;
            }
        }
        #endregion singleton
        #region Metodos
        public int ClasificarGravedad(int equipoID, decimal valorObservado, out Ent_NivelGravedad nivel)
        {
            nivel = null;
            Ent_Umbral u = Dat_Umbral.Instancia.BuscarUmbralEquipo(equipoID);
            if (u == null) return 1;

            decimal exceso = 0;
            if (valorObservado > u.valorMaximo) exceso = valorObservado - u.valorMaximo;
            else if (valorObservado < u.valorMinimo) exceso = u.valorMinimo - valorObservado;
            if (exceso <= 0) return 2;

            List<Ent_NivelGravedad> niveles = Dat_NivelGravedad.Instancia.ListarNivelgravedad();
            if (niveles.Count == 0) return 3;

            foreach (Ent_NivelGravedad x in niveles)
            {
                if (exceso >= x.excesoDesde && exceso <= x.excesoHasta)
                {
                    nivel = x;
                    return 0;
                }
            }
            //si el exceso supera todos los rangos, se toma el nivel mas alto
            nivel = niveles.OrderByDescending(y => y.excesoHasta).First();
            return 0;
        }

        public void InsertaIncidencia(Ent_Incidencia e)
        {
            Dat_Incidencia.Instancia.InsertaIncidencia(e);
        }
        #endregion Metodos
    }
}
