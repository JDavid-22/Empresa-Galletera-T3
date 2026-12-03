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
    public partial class MantenedorNivelgravedad : Form
    {
        public MantenedorNivelgravedad()
        {
            InitializeComponent();
            listarNivelgravedad();
            grupBoxDatos.Enabled = false;
            txtNivelgravedadID.Enabled = false;
        }
        public void listarNivelgravedad()
        {
            dgvNivelgravedad.DataSource = Log_NivelGravedad.Instancia.ListarNivelgravedad();
        }

        private void LimpiarVariables()
        {
            txtNivelgravedadID.Text = "";
            txtcodigo.Text = "";
            txtnombre.Text = "";
            txtexcesoDesde.Text = "";
            txtexcesoHasta.Text = "";
            cbkEstadoNivelgravedad.Checked = true;
        }

        private Boolean ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) || string.IsNullOrWhiteSpace(txtnombre.Text) || string.IsNullOrWhiteSpace(txtexcesoDesde.Text) || string.IsNullOrWhiteSpace(txtexcesoHasta.Text))
            {
                MessageBox.Show("Debe completar los datos obligatorios");
                return false;
            }
            decimal dexcesoDesde;
            if (!decimal.TryParse(txtexcesoDesde.Text.Trim(), out dexcesoDesde))
            {
                MessageBox.Show("El campo Exceso desde debe ser numérico");
                return false;
            }
            decimal dexcesoHasta;
            if (!decimal.TryParse(txtexcesoHasta.Text.Trim(), out dexcesoHasta))
            {
                MessageBox.Show("El campo Exceso hasta debe ser numérico");
                return false;
            }
            return true;
        }

        private void dgvNivelgravedad_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow filaActual = dgvNivelgravedad.Rows[e.RowIndex];
            txtNivelgravedadID.Text = filaActual.Cells[0].Value.ToString();
            txtcodigo.Text = filaActual.Cells[1].Value.ToString();
            txtnombre.Text = filaActual.Cells[2].Value.ToString();
            txtexcesoDesde.Text = filaActual.Cells[3].Value.ToString();
            txtexcesoHasta.Text = filaActual.Cells[4].Value.ToString();
            cbkEstadoNivelgravedad.Checked = Convert.ToBoolean(filaActual.Cells[5].Value);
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
            if (string.IsNullOrWhiteSpace(txtNivelgravedadID.Text))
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
            if (string.IsNullOrWhiteSpace(txtNivelgravedadID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            try
            {
                Ent_NivelGravedad c = new Ent_NivelGravedad();
                c.NivelgravedadID = int.Parse(txtNivelgravedadID.Text.Trim());
                cbkEstadoNivelgravedad.Checked = false;
                Log_NivelGravedad.Instancia.DeshabilitarNivelgravedad(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarNivelgravedad();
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
                Ent_NivelGravedad c = new Ent_NivelGravedad();
                c.codigo = txtcodigo.Text.Trim();
                c.nombre = txtnombre.Text.Trim();
                c.excesoDesde = decimal.Parse(txtexcesoDesde.Text.Trim());
                c.excesoHasta = decimal.Parse(txtexcesoHasta.Text.Trim());
                c.estado = cbkEstadoNivelgravedad.Checked;
                Log_NivelGravedad.Instancia.InsertaNivelgravedad(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarNivelgravedad();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_NivelGravedad c = new Ent_NivelGravedad();
                c.NivelgravedadID = int.Parse(txtNivelgravedadID.Text.Trim());
                c.codigo = txtcodigo.Text.Trim();
                c.nombre = txtnombre.Text.Trim();
                c.excesoDesde = decimal.Parse(txtexcesoDesde.Text.Trim());
                c.excesoHasta = decimal.Parse(txtexcesoHasta.Text.Trim());
                c.estado = cbkEstadoNivelgravedad.Checked;
                Log_NivelGravedad.Instancia.EditaNivelgravedad(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarNivelgravedad();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = false;
        }
    }
}
