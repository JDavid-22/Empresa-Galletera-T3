using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logOrdenTrabajo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly logOrdenTrabajo _instancia = new logOrdenTrabajo();
        //privado para evitar la instanciación directa
        public static logOrdenTrabajo Instancia
        {
            get
            {
                return logOrdenTrabajo._instancia;
            }
        }
        #endregion singleton

        #region metodos

        ///registra la OT preventiva; devuelve el id de la orden generada
        public int RegistrarOrdenPreventiva(entOrdenTrabajo ot, entOrdenTrabajoPreventiva pre, List<entTecnicoOrdenTrabajo> tecnicos)
        {
            ValidarProgramacion(ot, tecnicos);
            if (pre == null || pre.idPlanMantenimiento <= 0)
                throw new ArgumentException("Seleccione un plan de mantenimiento vigente.");

            return datOrdenTrabajo.Instancia.RegistrarOrdenPreventiva(ot, pre, tecnicos);
        }

        ///registra la OT correctiva; devuelve el id de la orden generada
        public int RegistrarOrdenCorrectiva(entOrdenTrabajo ot, entOrdenTrabajoCorrectiva cor, List<entDetalleOrdenTrabajo> operaciones, List<entTecnicoOrdenTrabajo> tecnicos)
        {
            ValidarProgramacion(ot, tecnicos);

            if (cor == null || cor.idEquipo <= 0)
                throw new ArgumentException("Seleccione el equipo afectado.");
            if (string.IsNullOrWhiteSpace(cor.motivo))
                throw new ArgumentException("Registre el motivo de la falla.");
            cor.motivo = cor.motivo.Trim();
            if (cor.motivo.Length > 300)
                throw new ArgumentException("El motivo no puede superar los 300 caracteres.");

            if (operaciones == null || operaciones.Count == 0)
                throw new ArgumentException("Defina al menos una operación correctiva.");
            if (operaciones.Any(o => o.idOperacion <= 0))
                throw new ArgumentException("Hay una operación correctiva no válida.");
            if (operaciones.GroupBy(o => o.idOperacion).Any(g => g.Count() > 1))
                throw new ArgumentException("No repita la misma operación en la orden de trabajo.");

            return datOrdenTrabajo.Instancia.RegistrarOrdenCorrectiva(ot, cor, operaciones, tecnicos);
        }

        #endregion metodos

        #region validaciones
        //// reglas comunes a la OT preventiva y correctiva
        private void ValidarProgramacion(entOrdenTrabajo ot, List<entTecnicoOrdenTrabajo> tecnicos)
        {
            if (ot == null)
                throw new ArgumentException("Los datos de la orden de trabajo son obligatorios.");
            if (ot.idTipoOrdenTrabajo < 0)
                throw new ArgumentException("Seleccione el tipo de orden de trabajo.");
            if (ot.horaFin <= ot.horaInicio)
                throw new ArgumentException("La hora de fin debe ser mayor que la hora de inicio.");

            if (tecnicos == null || tecnicos.Count == 0)
                throw new ArgumentException("Asigne al menos un técnico especialista.");
            if (tecnicos.Any(t => t.idTecnico <= 0))
                throw new ArgumentException("Hay un técnico no válido en la asignación.");
            if (tecnicos.GroupBy(t => t.idTecnico).Any(g => g.Count() > 1))
                throw new ArgumentException("No repita el mismo técnico en la orden de trabajo.");
        }
        #endregion validaciones
    }
}
