using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logPlanMantenimiento
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly logPlanMantenimiento _instancia = new logPlanMantenimiento();
        //privado para evitar la instanciación directa
        public static logPlanMantenimiento Instancia
        {
            get
            {
                return logPlanMantenimiento._instancia;
            }
        }
        #endregion singleton

        #region metodos

        ///listado de planes según estado
        public List<entPlanMantenimiento> ListarPlanPorEstado(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                throw new ArgumentException("Indique el estado del plan de mantenimiento.");
            return datPlanMantenimiento.Instancia.ListarPlanPorEstado(estado.Trim());
        }

        ///listado de planes vigentes (los que se pueden programar)
        public List<entPlanMantenimiento> ListarPlanVigente()
        {
            return datPlanMantenimiento.Instancia.ListarPlanPorEstado("Vigente");
        }

        ///operaciones y equipo del plan seleccionado
        public List<entDetallePlanMantenimiento> ListarDetallePlan(int idPlanMantenimiento)
        {
            if (idPlanMantenimiento <= 0)
                throw new ArgumentException("Seleccione un plan de mantenimiento.");
            return datPlanMantenimiento.Instancia.ListarDetallePlan(idPlanMantenimiento);
        }

        #endregion metodos
    }
}
