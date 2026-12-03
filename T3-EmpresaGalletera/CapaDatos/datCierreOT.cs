using System;
using System.Collections.Generic;
using System.Data;
using CapaEntidad.CierreOT;
using static CapaDatos.CierreOT.ConsultasCierre;

namespace CapaDatos.CierreOT
{
    public sealed class datCierreOT
    {
        public static datCierreOT Instancia { get; } = new datCierreOT();
        private datCierreOT() { }

        public entSesion Sesion()
        {
            DataRow r = ConsultasCierre.Instancia.Consultar("cotSesion").Rows[0];
            return new entSesion { Responsable = (string)r["Responsable"], Almacen = (bool)r["Almacen"],
                Tecnico = (bool)r["Tecnico"], Jefe = (bool)r["Jefe"] };
        }

        public List<entOrdenTrabajoCierre> Bandeja(string area)
        {
            var lista = new List<entOrdenTrabajoCierre>();
            foreach (DataRow r in ConsultasCierre.Instancia.Consultar("cotBandeja", Texto("@Area", area, 10)).Rows)
                lista.Add(new entOrdenTrabajoCierre { Origen = (int)r["Origen"], LocalID = (int)r["LocalID"],
                    Revision = (int)r["Revision"], Codigo = (string)r["OT"], Equipo = (string)r["Equipo"], Estado = (string)r["Estado"] });
            return lista;
        }

        public DataTable Detalle(int ot) => ConsultasCierre.Instancia.Consultar("cotDetalle", Entero("@OT", ot));
        public DataTable Informe(int ot) => ConsultasCierre.Instancia.Consultar("cotInforme", Entero("@OT", ot));
        public DataTable Historial(int ot) => ConsultasCierre.Instancia.Consultar("cotHistorial", Entero("@OT", ot));

        public void Registrar(entIntervencion intervencion)
        {
            ConsultasCierre.Instancia.Consultar("cotIntervenir", Entero("@OT", intervencion.OT.LocalID),
                Entero("@Revision", intervencion.OT.Revision), Texto("@Accion", intervencion.Accion, 12),
                Texto("@Nota", intervencion.Nota, 250), Decimal("@Horas", intervencion.Horas, 5),
                Decimal("@Tarifa", intervencion.Tarifa, 10), ConsultasCierre.Detalle(intervencion.Devoluciones));
        }
    }
}
