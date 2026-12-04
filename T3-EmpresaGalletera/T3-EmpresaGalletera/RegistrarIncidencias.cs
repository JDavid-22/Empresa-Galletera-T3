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
    public partial class RegistrarIncidencias : Form
    {
        private Ent_NivelGravedad nivelClasificado = null;
        private List<Ent_Componente> listaComponentes = new List<Ent_Componente>();
        public RegistrarIncidencias()
        {
            InitializeComponent();
            cargarListas();
        }

        private void cargarListas()
        {
            listaComponentes = Log_Componente.Instancia.ListarComponente();

            cboEquipo.DisplayMember = "nombre";
            cboEquipo.ValueMember = "EquipoID";
            cboEquipo.DataSource = Log_Equipo.Instancia.ListarEquipo();

            cboTipoincidencia.DisplayMember = "descripcion";
            cboTipoincidencia.ValueMember = "TipoincidenciaID";
            cboTipoincidencia.DataSource = Log_TipoIncidencia.Instancia.ListarTipoincidencia();

            cargarComponentes();
            LimpiarNivel();
        }

        private void cargarComponentes()
        {
            if (cboEquipo.SelectedValue == null) return;
            int idEquipo = Convert.ToInt32(cboEquipo.SelectedValue);
            cboComponente.DisplayMember = "nombre";
            cboComponente.ValueMember = "ComponenteID";
            cboComponente.DataSource = listaComponentes.Where(c => c.EquipoID == idEquipo).ToList();
        }

        private void LimpiarNivel()
        {
            nivelClasificado = null;
            txtNivelGravedad.Text = "";
            btnGrabar.Enabled = false;
        }

        private Boolean ValidarDatos()
        {
            if (cboEquipo.SelectedValue == null || cboComponente.SelectedValue == null ||
                cboTipoincidencia.SelectedValue == null || string.IsNullOrWhiteSpace(txtValorObservado.Text))
            {
                MessageBox.Show("Debe completar los datos obligatorios");
                return false;
            }
            decimal valor;
            if (!decimal.TryParse(txtValorObservado.Text.Trim(), out valor))
            {
                MessageBox.Show("El valor observado debe ser numérico");
                return false;
            }
            return true;
        }

        private void cboEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cargarComponentes();
            LimpiarNivel();
        }

        private void txtValorObservado_TextChanged(object sender, EventArgs e)
        {
            LimpiarNivel();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            try
            {
                int idEquipo = Convert.ToInt32(cboEquipo.SelectedValue);
                decimal valor = decimal.Parse(txtValorObservado.Text.Trim());
                Ent_NivelGravedad nivel;
                int resultado = Log_Incidencia.Instancia.ClasificarGravedad(idEquipo, valor, out nivel);

                if (resultado == 1)
                {
                    MessageBox.Show("El equipo no tiene umbrales de tolerancia registrados");   //A3
                }
                else if (resultado == 2)
                {
                    MessageBox.Show("El valor observado se encuentra dentro de los límites de tolerancia");   //A5
                }
                else if (resultado == 3)
                {
                    MessageBox.Show("No hay niveles de gravedad registrados");   //A4
                }
                else
                {
                    nivelClasificado = nivel;
                    txtNivelGravedad.Text = nivel.nombre;
                    btnGrabar.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;
            if (nivelClasificado == null)
            {
                MessageBox.Show("Primero debe verificar el umbral de tolerancia");
                return;
            }
            try
            {
                Ent_Incidencia i = new Ent_Incidencia();
                i.EquipoID = Convert.ToInt32(cboEquipo.SelectedValue);
                i.ComponenteID = Convert.ToInt32(cboComponente.SelectedValue);
                i.TipoincidenciaID = Convert.ToInt32(cboTipoincidencia.SelectedValue);
                i.NivelgravedadID = nivelClasificado.NivelgravedadID;
                i.valorObservado = decimal.Parse(txtValorObservado.Text.Trim());
                Log_Incidencia.Instancia.InsertaIncidencia(i);

                MessageBox.Show("Incidencia registrada correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }
            txtValorObservado.Text = "";
            LimpiarNivel();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
