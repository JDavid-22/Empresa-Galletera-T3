using CapaEntidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Detección_Automática_de_Incidencias
{
    public partial class MantenedorUmbral : Form
    {
        public MantenedorUmbral()
        {
            InitializeComponent();
            cargarEquipos();
            listarUmbral();
            grupBoxDatos.Enabled = false;
            txtUmbralID.Enabled = false;
        }
        public void listarUmbral()
        {
            dgvUmbral.DataSource = Log_Umbral.Instancia.ListarUmbral();
        }

        private Boolean ValidarDatos()
        {
            if (cboEquipoID.SelectedValue == null || string.IsNullOrWhiteSpace(txtvalorMinimo.Text) || string.IsNullOrWhiteSpace(txtvalorMaximo.Text))
            {
                MessageBox.Show("Debe completar los datos obligatorios");
                return false;
            }
            decimal dvalorMinimo;
            if (!decimal.TryParse(txtvalorMinimo.Text.Trim(), out dvalorMinimo))
            {
                MessageBox.Show("El campo Valor mínimo debe ser numérico");
                return false;
            }
            decimal dvalorMaximo;
            if (!decimal.TryParse(txtvalorMaximo.Text.Trim(), out dvalorMaximo))
            {
                MessageBox.Show("El campo Valor máximo debe ser numérico");
                return false;
            }
            return true;
        }
        private void LimpiarVariables()
        {
            txtUmbralID.Text = "";
            if (cboEquipoID.Items.Count > 0) cboEquipoID.SelectedIndex = 0;
            txtvalorMinimo.Text = "";
            txtvalorMaximo.Text = "";
            cbkEstadoUmbral.Checked = true;
        }

        private void cargarEquipos()
        {
            cboEquipoID.DisplayMember = "nombre";
            cboEquipoID.ValueMember = "EquipoID";
            cboEquipoID.DataSource = Log_Equipo.Instancia.ListarEquipo();
        }

        private void btnNuev_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = true;
            btnAgregar.Visible = true;
            LimpiarVariables();
            btnModificar.Visible = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUmbralID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            grupBoxDatos.Enabled = true;
            btnModificar.Visible = true;
            btnAgregar.Visible = false;
        }

        private void btnDesha_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUmbralID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            try
            {
                Ent_Umbral c = new Ent_Umbral();
                c.UmbralID = int.Parse(txtUmbralID.Text.Trim());
                cbkEstadoUmbral.Checked = false;
                Log_Umbral.Instancia.DeshabilitarUmbral(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarUmbral();
        }

        private void btnSalirr_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAgregarr_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_Umbral c = new Ent_Umbral();
                c.EquipoID = Convert.ToInt32(cboEquipoID.SelectedValue);
                c.valorMinimo = decimal.Parse(txtvalorMinimo.Text.Trim());
                c.valorMaximo = decimal.Parse(txtvalorMaximo.Text.Trim());
                c.estado = cbkEstadoUmbral.Checked;
                Log_Umbral.Instancia.InsertaUmbral(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarUmbral();
        }

        private void btnModificarr_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_Umbral c = new Ent_Umbral();
                c.UmbralID = int.Parse(txtUmbralID.Text.Trim());
                c.EquipoID = Convert.ToInt32(cboEquipoID.SelectedValue);
                c.valorMinimo = decimal.Parse(txtvalorMinimo.Text.Trim());
                c.valorMaximo = decimal.Parse(txtvalorMaximo.Text.Trim());
                c.estado = cbkEstadoUmbral.Checked;
                Log_Umbral.Instancia.EditaUmbral(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarUmbral();
        }

        private void btnCancelarr_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = false;

        }

        private void dgvUmbral_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow filaActual = dgvUmbral.Rows[e.RowIndex];
            txtUmbralID.Text = filaActual.Cells[0].Value.ToString();
            cboEquipoID.SelectedValue = Convert.ToInt32(filaActual.Cells[1].Value);
            txtvalorMinimo.Text = filaActual.Cells[2].Value.ToString();
            txtvalorMaximo.Text = filaActual.Cells[3].Value.ToString();
            cbkEstadoUmbral.Checked = Convert.ToBoolean(filaActual.Cells[4].Value);
        }
    }
}
