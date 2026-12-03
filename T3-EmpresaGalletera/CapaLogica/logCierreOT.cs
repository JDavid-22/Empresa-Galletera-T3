using System;
using System.Collections.Generic;
using System.Data;
using CapaDatos.CierreOT;
using CapaEntidad.CierreOT;

namespace CapaLogica.CierreOT
{
    public sealed class logCierreOT
    {
        public static logCierreOT Instancia { get; } = new logCierreOT();
        private logCierreOT() { }
        public entSesion Sesion() => datCierreOT.Instancia.Sesion();
        public List<entOrdenTrabajoCierre> Bandeja(string area) => datCierreOT.Instancia.Bandeja(area);
        public DataTable Detalle(int ot) => datCierreOT.Instancia.Detalle(ot);
        public DataTable Informe(int ot) => datCierreOT.Instancia.Informe(ot);
        public DataTable Historial(int ot) => datCierreOT.Instancia.Historial(ot);
        public void Registrar(entIntervencion i)
        {
            if (i.OT == null) throw new ArgumentException("Seleccione una orden de trabajo.");
            if (i.Accion == "Finalizar" && !(i.Horas > 0)) throw new ArgumentException("Ingrese las horas reales de este tramo.");
            if (i.Accion == "Cerrar" && !(i.Tarifa > 0)) throw new ArgumentException("Ingrese la tarifa por hora.");
            if ((i.Accion == "Finalizar" || i.Accion == "Aprobar" || i.Accion == "Reabrir") && string.IsNullOrWhiteSpace(i.Nota))
                throw new ArgumentException("Registre el trabajo realizado o el resultado de la prueba.");
            datCierreOT.Instancia.Registrar(i);
        }
    }
}
