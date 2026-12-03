using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaLogica
{
    public class LogAnalisisFallas
    {
        private const int DIAS_HISTORIAL = 30;
        public List<EntIncidencias> ObtenerHistorial(EntIncidencias seleccionada)
        {
            DateTime desde = DateTime.Now.AddDays(-DIAS_HISTORIAL);

            List<EntIncidencias> historial = LogIncidencias.Instancia
                .ListarPorEquipo(seleccionada.EquiposID)
                .Where(i => i.FechaHora >= desde)
                .OrderBy(i => i.FechaHora)
                .ToList();
            if (!historial.Any(i => i.IncidenciasID == seleccionada.IncidenciasID))
                historial.Add(seleccionada);

            return historial;
        }
        #region singleton
        private static readonly LogAnalisisFallas _instancia = new LogAnalisisFallas();
        public static LogAnalisisFallas Instancia
        {
            get { return LogAnalisisFallas._instancia; }
        }
        #endregion singleton

        private const int UMBRAL = 3;   

        #region metodos
        public List<EntAnalisisFallas> ListarAnalisis()
        {
            return DatAnalisisFallas.Instancia.ListarAnalisis();
        }

        public int ObtenerUmbral()
        {
            return UMBRAL;
        }

        // Nivel según cuántas incidencias se marcaron
        public string CalcularNivel(int frecuencia)
        {
            if (frecuencia < UMBRAL) return "Baja";
            if (frecuencia < UMBRAL * 2) return "Media";
            return "Alta";
        }

        public string CalcularResultado(int frecuencia)
        {
            if (frecuencia >= UMBRAL)
                return "Falla recurrente: requiere acción correctiva";
            return "Falla ocasional: mantener seguimiento";
        }

        // Devuelve el código (ID) del análisis guardado
        public int RegistrarAnalisis(EntAnalisisFallas a)
        {
            // 1. Revisar que no falte nada
            if (string.IsNullOrWhiteSpace(a.Responsable))
                throw new Exception("Debe indicar el responsable.");
            if (string.IsNullOrWhiteSpace(a.Descripcion))
                throw new Exception("Debe describir la falla.");
            if (a.FechaAnalisis.Date > DateTime.Now.Date)
                throw new Exception("La fecha de análisis no puede ser futura.");
            if (a.EquiposAfectados == null || a.EquiposAfectados.Count == 0)
                throw new Exception("Seleccione al menos un equipo afectado.");
            if (a.IncidenciasRelacionadas == null || a.IncidenciasRelacionadas.Count == 0)
                throw new Exception("Marque al menos una incidencia del historial.");

            // 2. Calcular todo automáticamente
            a.UmbralRecurrencia = UMBRAL;
            a.FrecuenciaFalla = a.IncidenciasRelacionadas.Count;
            a.NivelRecurrencia = CalcularNivel(a.FrecuenciaFalla);
            a.ResultadoAnalisis = CalcularResultado(a.FrecuenciaFalla);

            // 3. Si es recurrente, la causa raíz es obligatoria
            if (a.FrecuenciaFalla >= UMBRAL && string.IsNullOrWhiteSpace(a.CausaRaiz))
                throw new Exception("La falla es recurrente: debe indicar la causa raíz.");

            a.Estado = "Abierto";

            return DatAnalisisFallas.Instancia.InsertarAnalisis(a);
        }
        #endregion metodos
    }
}