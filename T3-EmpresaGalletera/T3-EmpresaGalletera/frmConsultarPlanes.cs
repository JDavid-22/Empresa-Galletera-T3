using CapaLogica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_EmpresaGalletera
{
    public class frmConsultarPlanes : Form
    {
        private DataGridView dgvPlanes = new DataGridView();

        private void InitializeComponent()
        {

        }

        public frmConsultarPlanes()
        {
            Text = "Planes de mantenimiento registrados";
            Size = new Size(900, 450);
            StartPosition = FormStartPosition.CenterParent;

            dgvPlanes.Dock = DockStyle.Fill;
            dgvPlanes.ReadOnly = true;
            dgvPlanes.AllowUserToAddRows = false;
            dgvPlanes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(dgvPlanes);
            Load += (s, e) =>
            {
                try { dgvPlanes.DataSource = logPlanMantenimiento3.Instancia.ListarPlan(); }
                catch (Exception ex) { MessageBox.Show("Error al consultar.\n" + ex.Message); }
            };
        }
    }
}
