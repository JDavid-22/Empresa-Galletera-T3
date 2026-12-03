using System;
using System.Windows.Forms;
using CapaEntidad.CierreOT;
using CapaLogica.CierreOT;

namespace T3_EmpresaGalletera.CierreOT
{
    internal sealed class frmValidacion : Bandeja
    {
        private readonly DataGridView detalle = Grilla(), informe = Grilla(), historial = Grilla();
        private readonly TextBox prueba = new TextBox { Width = 370, MaxLength = 250 };
        private readonly NumericUpDown tarifa = new NumericUpDown { Maximum = 99999999.99M, DecimalPlaces = 2 };
        private readonly Button aprobar, reabrir, cerrar;

        public frmValidacion() : base("Jefe")
        {
            Fila(Etiqueta("Detalle de componentes y devoluciones"));
            Fila(detalle, 38);
            Fila(Etiqueta("Intervención y consolidación de costos"));
            Fila(informe, 22);
            Fila(Etiqueta("Historial de la OT"));
            Fila(historial, 40);
            aprobar = Boton("Prueba conforme", () => Registrar("Aprobar"));
            reabrir = Boton("Devolver al técnico", () => Registrar("Reabrir"));
            cerrar = Boton("Consolidar y cerrar OT", () => Registrar("Cerrar"));
            Fila(Barra(Etiqueta("Resultado de la prueba"), prueba, aprobar, reabrir));
            Fila(Barra(Etiqueta("Tarifa de mano de obra por hora"), tarifa, cerrar));
            Fila(aviso);
        }

        protected override void CargarSeleccion()
        {
            aprobar.Enabled = reabrir.Enabled = cerrar.Enabled = false;
            detalle.DataSource = informe.DataSource = historial.DataSource = null;
            prueba.Clear(); tarifa.Value = 0;
            if (OT == null) { aviso.Text = "No hay órdenes para validar o consultar."; return; }
            Vincular(detalle, logCierreOT.Instancia.Detalle(OT.LocalID));
            Vincular(informe, logCierreOT.Instancia.Informe(OT.LocalID));
            Vincular(historial, logCierreOT.Instancia.Historial(OT.LocalID));
            aprobar.Enabled = reabrir.Enabled = prueba.Enabled = OT.Estado == "Por validar";
            cerrar.Enabled = tarifa.Enabled = OT.Estado == "Conforme";
            aviso.Text = OT.Estado == "Cerrada" ? "OT cerrada. Informe disponible para consulta." : OT.Estado;
        }

        private void Registrar(string accion)
        {
            if (accion == "Cerrar" && MessageBox.Show(this, "¿Consolidar los costos, declarar el equipo operativo y cerrar la OT?",
                "Cierre definitivo", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            logCierreOT.Instancia.Registrar(new entIntervencion { OT = OT, Accion = accion,
                Nota = accion == "Cerrar" ? null : prueba.Text.Trim(), Tarifa = accion == "Cerrar" ? tarifa.Value : (decimal?)null });
            MessageBox.Show(this, accion == "Cerrar" ? "Costos consolidados y OT cerrada." : "Resultado registrado.");
            Recargar();
        }
    }
}
