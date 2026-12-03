using System;
using System.Drawing;
using System.Windows.Forms;
using CapaLogica.CierreOT;

namespace T3_EmpresaGalletera.CierreOT
{
    public sealed class frmCierreOT : Form
    {
        private readonly TabControl areas = new TabControl { Dock = DockStyle.Fill };
        public frmCierreOT()
        {
            Text = "Orden de salida y cierre de OT";
            ClientSize = new Size(1100, 650);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(areas);
            Shown += (s, e) => Conectar();
            areas.SelectedIndexChanged += (s, e) => Actualizar();
        }

        private void Conectar()
        {
            try
            {
                var sesion = logCierreOT.Instancia.Sesion();
                Text += " · " + sesion.Responsable;
                if (sesion.Almacen) Agregar("Almacén · Orden de salida", new frmOrdenSalida());
                if (sesion.Tecnico) Agregar("Técnico · Intervención", new frmIntervencion());
                if (sesion.Jefe) Agregar("Jefatura · Validación y costos", new frmValidacion());
                if (areas.TabCount == 0) throw new InvalidOperationException("Su cuenta de Windows requiere un rol de CierreOT.");
                Actualizar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Acceso a CierreOT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void Agregar(string titulo, Bandeja panel)
        {
            var pagina = new TabPage(titulo);
            pagina.Controls.Add(panel);
            areas.TabPages.Add(pagina);
        }

        private void Actualizar()
        {
            var pagina = areas.SelectedTab;
            if (pagina != null && pagina.Controls.Count > 0) ((Bandeja)pagina.Controls[0]).Recargar();
        }
    }
}
