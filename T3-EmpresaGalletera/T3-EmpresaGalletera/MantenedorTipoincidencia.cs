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
    public partial class MantenedorTipoincidencia : Form
    {
        public MantenedorTipoincidencia()
        {
            InitializeComponent();
            listarTipoincidencia();
            grupBoxDatos.Enabled = false;
            txtTipoincidenciaID.Enabled = false;
        }
        public void listarTipoincidencia()
        {
            dgvTipoincidencia.DataSource = Log_TipoIncidencia.Instancia.ListarTipoincidencia();
        }

        private Boolean ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) || string.IsNullOrWhiteSpace(txtdescripcion.Text))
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

        private void LimpiarVariables()
        {
            txtTipoincidenciaID.Text = "";
            txtcodigo.Text = "";
            txtdescripcion.Text = "";
            cbkEstadoTipoincidencia.Checked = true;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTipoincidenciaID.Text))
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
            if (string.IsNullOrWhiteSpace(txtTipoincidenciaID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            try
            {
                Ent_TipoIncidencia c = new Ent_TipoIncidencia();
                c.TipoincidenciaID = int.Parse(txtTipoincidenciaID.Text.Trim());
                cbkEstadoTipoincidencia.Checked = false;
                Log_TipoIncidencia.Instancia.DeshabilitarTipoincidencia(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarTipoincidencia();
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
                Ent_TipoIncidencia c = new Ent_TipoIncidencia();
                c.codigo = txtcodigo.Text.Trim();
                c.descripcion = txtdescripcion.Text.Trim();
                c.estado = cbkEstadoTipoincidencia.Checked;
                Log_TipoIncidencia.Instancia.InsertaTipoincidencia(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarTipoincidencia();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_TipoIncidencia c = new Ent_TipoIncidencia();
                c.TipoincidenciaID = int.Parse(txtTipoincidenciaID.Text.Trim());
                c.codigo = txtcodigo.Text.Trim();
                c.descripcion = txtdescripcion.Text.Trim();
                c.estado = cbkEstadoTipoincidencia.Checked;
                Log_TipoIncidencia.Instancia.EditaTipoincidencia(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarTipoincidencia();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow filaActual = dgvTipoincidencia.Rows[e.RowIndex];
            txtTipoincidenciaID.Text = filaActual.Cells[0].Value.ToString();
            txtcodigo.Text = filaActual.Cells[1].Value.ToString();
            txtdescripcion.Text = filaActual.Cells[2].Value.ToString();
            cbkEstadoTipoincidencia.Checked = Convert.ToBoolean(filaActual.Cells[3].Value);
        }
    }
}
