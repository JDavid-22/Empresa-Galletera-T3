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
    public partial class MantenedorEquipo : Form
    {
        public MantenedorEquipo()
        {
            InitializeComponent();
            listarEquipo();
            grupBoxDatos.Enabled = false;
            txtEquipoID.Enabled = false;
        }
        public void listarEquipo()
        {
            dgvEquipo.DataSource = Log_Equipo.Instancia.ListarEquipo();
        }
        private Boolean ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) || string.IsNullOrWhiteSpace(txtnombre.Text) || string.IsNullOrWhiteSpace(txttipo.Text) || string.IsNullOrWhiteSpace(txtubicacion.Text))
            {
                MessageBox.Show("Debe completar los datos obligatorios");
                return false;
            }
            return true;
        }

        private void LimpiarVariables()
        {
            txtEquipoID.Text = "";
            txtcodigo.Text = "";
            txtnombre.Text = "";
            txttipo.Text = "";
            txtubicacion.Text = "";
            cbkEstadoEquipo.Checked = true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = true;
            btnAgregar.Visible = true;
            LimpiarVariables();
            btnModificar.Visible = false;
        }

        private void dgvEquipo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow filaActual = dgvEquipo.Rows[e.RowIndex];
            txtEquipoID.Text = filaActual.Cells[0].Value.ToString();
            txtcodigo.Text = filaActual.Cells[1].Value.ToString();
            txtnombre.Text = filaActual.Cells[2].Value.ToString();
            txttipo.Text = filaActual.Cells[3].Value.ToString();
            txtubicacion.Text = filaActual.Cells[4].Value.ToString();
            cbkEstadoEquipo.Checked = Convert.ToBoolean(filaActual.Cells[5].Value);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEquipoID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            grupBoxDatos.Enabled = true;
            btnModificar.Visible = true;
            btnAgregar.Visible = false;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_Equipo c = new Ent_Equipo();
                c.EquipoID = int.Parse(txtEquipoID.Text.Trim());
                c.codigo = txtcodigo.Text.Trim();
                c.nombre = txtnombre.Text.Trim();
                c.tipo = txttipo.Text.Trim();
                c.ubicacion = txtubicacion.Text.Trim();
                c.estado = cbkEstadoEquipo.Checked;
                Log_Equipo.Instancia.EditaEquipo(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarEquipo();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                Ent_Equipo c = new Ent_Equipo();
                c.codigo = txtcodigo.Text.Trim();
                c.nombre = txtnombre.Text.Trim();
                c.tipo = txttipo.Text.Trim();
                c.ubicacion = txtubicacion.Text.Trim();
                c.estado = cbkEstadoEquipo.Checked;
                Log_Equipo.Instancia.InsertaEquipo(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarEquipo();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEquipoID.Text))
            {
                MessageBox.Show("Seleccione un registro con doble clic en la grilla");
                return;
            }
            try
            {
                Ent_Equipo c = new Ent_Equipo();
                c.EquipoID = int.Parse(txtEquipoID.Text.Trim());
                cbkEstadoEquipo.Checked = false;
                Log_Equipo.Instancia.DeshabilitarEquipo(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            LimpiarVariables();
            grupBoxDatos.Enabled = false;
            listarEquipo();
        }
    }
}
