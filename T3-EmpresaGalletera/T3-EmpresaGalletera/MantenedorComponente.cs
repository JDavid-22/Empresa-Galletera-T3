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
    public partial class MantenedorComponente : Form
    {
        public MantenedorComponente()
        {
            InitializeComponent();
            cargarEquipos();
            listarComponente();
            grupBoxDatos.Enabled = false;
            txtComponenteID.Enabled = false;
        }
        private void cargarEquipos()
        {
            cboEquipoID.DisplayMember = "nombre";
            cboEquipoID.ValueMember = "EquipoID";
            cboEquipoID.DataSource = Log_Equipo.Instancia.ListarEquipo();
        }

        private void LimpiarVariables()
        {
            txtComponenteID.Text = "";
            txtcodigo.Text = "";
            if (cboEquipoID.Items.Count > 0) cboEquipoID.SelectedIndex = 0;
            txtnombre.Text = "";
            txttipo.Text = "";
            cbkEstadoComponente.Checked = true;
        }

        public void listarComponente()
        {
            dgvComponente.DataSource = Log_Componente.Instancia.ListarComponente();
        }

        private Boolean ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) || cboEquipoID.SelectedValue == null || string.IsNullOrWhiteSpace(txtnombre.Text) || string.IsNullOrWhiteSpace(txttipo.Text))
            {
                MessageBox.Show("Debe completar los datos obligatorios");
                return false;
            }
            return true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = true;
            btnAgregar.Visible = true;
            LimpiarVariables();
            btnModificar.Visible = false;
        }


        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComponenteID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            grupBoxDatos.Enabled = true;
            btnModificar.Visible = true;
            btnAgregar.Visible = false;

        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComponenteID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            try
            {
                Ent_Componente c = new Ent_Componente();
                c.ComponenteID = int.Parse(txtComponenteID.Text.Trim());
                cbkEstadoComponente.Checked = false;
                Log_Componente.Instancia.DeshabilitarComponente(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarComponente();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_Componente c = new Ent_Componente();
                c.codigo = txtcodigo.Text.Trim();
                c.EquipoID = Convert.ToInt32(cboEquipoID.SelectedValue);
                c.nombre = txtnombre.Text.Trim();
                c.tipo = txttipo.Text.Trim();
                c.estado = cbkEstadoComponente.Checked;
                Log_Componente.Instancia.InsertaComponente(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarComponente();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_Componente c = new Ent_Componente();
                c.ComponenteID = int.Parse(txtComponenteID.Text.Trim());
                c.codigo = txtcodigo.Text.Trim();
                c.EquipoID = Convert.ToInt32(cboEquipoID.SelectedValue);
                c.nombre = txtnombre.Text.Trim();
                c.tipo = txttipo.Text.Trim();
                c.estado = cbkEstadoComponente.Checked;
                Log_Componente.Instancia.EditaComponente(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarComponente();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = false;
        }

        private void dgvComponente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow filaActual = dgvComponente.Rows[e.RowIndex];
            txtComponenteID.Text = filaActual.Cells[0].Value.ToString();
            txtcodigo.Text = filaActual.Cells[1].Value.ToString();
            cboEquipoID.SelectedValue = Convert.ToInt32(filaActual.Cells[2].Value);
            txtnombre.Text = filaActual.Cells[3].Value.ToString();
            txttipo.Text = filaActual.Cells[4].Value.ToString();
            cbkEstadoComponente.Checked = Convert.ToBoolean(filaActual.Cells[5].Value);
        }
    }
}
