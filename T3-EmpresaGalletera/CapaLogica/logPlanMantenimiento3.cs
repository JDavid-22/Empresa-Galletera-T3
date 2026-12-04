using CapaEntidad;
using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logPlanMantenimiento3
    {
        #region singleton
        private static readonly logPlanMantenimiento3 _instancia = new logPlanMantenimiento3();
        public static logPlanMantenimiento3 Instancia
        {
            get { return logPlanMantenimiento3._instancia; }
        }
        #endregion singleton

        #region metodos
        ///inserta (aquí van las reglas de negocio antes de ir a la BD)
        public int RegistrarPlan(entPlanMantenimiento2 plan)
        {
            if (plan.AnalisisdeFallasID <= 0)
                throw new Exception("Seleccione un análisis de fallas.");
            if (plan.EquipoID <= 0)
                throw new Exception("Seleccione el equipo a intervenir.");
            if (string.IsNullOrWhiteSpace(plan.Prioridad))
                throw new Exception("Seleccione la prioridad del plan.");
            if (plan.Acciones == null || plan.Acciones.Count == 0)
                throw new Exception("Registre al menos una acción preventiva por componente.");

            List<int> repetidos = new List<int>();
            foreach (entPlanComponente2 a in plan.Acciones)
            {
                if (a.ComponenteID <= 0)
                    throw new Exception("Todas las acciones deben tener un componente.");
                if (string.IsNullOrWhiteSpace(a.AccionPreventiva))
                    throw new Exception("Todas las acciones deben tener una descripción.");
                if (a.TiempoParadaHoras <= 0 || a.TiempoParadaHoras > 999.99m)
                    throw new Exception("El tiempo de parada debe estar entre 0.01 y 999.99 horas.");
                if (repetidos.Contains(a.ComponenteID))
                    throw new Exception("Un componente solo puede tener una acción por plan (está repetido).");
                repetidos.Add(a.ComponenteID);
            }

            return datPlanMantenimiento1.Instancia.InsertarPlan(plan);
        }

        ///listado
        public List<entPlanResumen2> ListarPlan()
        {
            return datPlanMantenimiento1.Instancia.ListarPlan();
        }
        #endregion metodos
    }
}
