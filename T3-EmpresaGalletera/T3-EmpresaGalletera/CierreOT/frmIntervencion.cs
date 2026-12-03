using System;
using System.Data;
using System.Windows.Forms;
using CapaEntidad.CierreOT;
using CapaLogica.CierreOT;

namespace T3_EmpresaGalletera.CierreOT
{
    internal sealed class frmIntervencion : Bandeja
    {
        private readonly DataGridView detalle = Grilla();
        private readonly DataGridView historial = Grilla();
        private readonly TextBox nota = new TextBox { Width = 370, MaxLength = 250 };
        private readonly NumericUpDown horas = new NumericUpDown { DecimalPlaces = 2, Maximum = 999.99M, Increment = 0.25M };
        private readonly Button iniciar, finalizar;

        public frmIntervencion() : base("Tecnico")
        {
            Fila(Etiqueta("Componentes entregados · Indique sobrantes en la columna Devolver"));
            Fila(detalle, 60);
            Fila(Etiqueta("Historial de la intervención y resultados de las pruebas"));
            Fila(historial, 40);
            Fila(Barra(Etiqueta("Trabajo realizado"), nota, Etiqueta("Horas de este tramo"), horas));
            iniciar = Boton("Iniciar intervención", () => Registrar("Iniciar"));
            finalizar = Boton("Finalizar y enviar a validación", () => Registrar("Finalizar"));
            Fila(Barra(iniciar, finalizar));
            Fila(aviso);
            detalle.DataError += (s, e) => { e.ThrowException = false; aviso.Text = "Ingrese una cantidad entera."; };
        }

        protected override void CargarSeleccion()
        {
            iniciar.Enabled = finalizar.Enabled = false;
            detalle.DataSource = historial.DataSource = null;
            nota.Clear(); horas.Value = 0;
            if (OT == null) { aviso.Text = "No hay órdenes de trabajo pendientes de intervención."; return; }
            var tabla = logCierreOT.Instancia.Detalle(OT.LocalID);
            tabla.Columns.Add(new DataColumn("Devolver", typeof(int)) { DefaultValue = 0 });
            bool ejecutar = OT.Estado == "En ejecución";
            Vincular(detalle, tabla, ejecutar ? "Devolver" : null);
            Vincular(historial, logCierreOT.Instancia.Historial(OT.LocalID));
            iniciar.Enabled = OT.Estado == "Despachada";
            finalizar.Enabled = nota.Enabled = horas.Enabled = ejecutar;
            aviso.Text = ejecutar ? "Al finalizar se reintegrarán los sobrantes y se avisará a Jefatura." : "Salida registrada. La OT está lista para iniciar.";
        }

        private void Registrar(string accion)
        {
            var registro = new entIntervencion { OT = OT, Accion = accion };
            if (accion == "Finalizar")
            {
                registro.Devoluciones = Cantidades(detalle, "Devolver");
                registro.Horas = horas.Value;
                registro.Nota = nota.Text.Trim();
            }
            logCierreOT.Instancia.Registrar(registro);
            MessageBox.Show(this, accion == "Iniciar" ? "Inicio de intervención registrado." : "Intervención enviada a Jefatura.");
            Recargar();
        }
    }
}
