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

namespace T3_EmpresaGalletera
{
    public partial class frmPlanMantenimiento : Form
    {
        private List<entObservacionAjuste2> observaciones = new List<entObservacionAjuste2>();
        private bool cargando = false;

        public frmPlanMantenimiento()
        {
            InitializeComponent();
            cmbAnalisis.SelectedIndexChanged += cmbAnalisis_SelectedIndexChanged;
            cmbEquipo.SelectedIndexChanged += cmbEquipo_SelectedIndexChanged;
            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevoPlan.Click += btnNuevoPlan_Click_1;
            btnGrabarPlan.Click += btnGrabarPlan_Click;
            btnConsultar.Click += btnConsultar_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            try { CargarCombos(); }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.\n" + ex.Message);
            }
            ActualizarEstado();
        }

        private void ConfigurarGrid()
        {
            dtgAcciones.Columns.Clear();
            DataGridViewComboBoxColumn colComp = new DataGridViewComboBoxColumn();
            colComp.Name = "colComponente";
            colComp.HeaderText = "Componente";
            colComp.Width = 160;
            dtgAcciones.Columns.Add(colComp);

            DataGridViewTextBoxColumn colAccion = new DataGridViewTextBoxColumn();
            colAccion.Name = "colAccion";
            colAccion.HeaderText = "Acción preventiva";
            colAccion.Width = 260;
            dtgAcciones.Columns.Add(colAccion);

            DataGridViewTextBoxColumn colTiempo = new DataGridViewTextBoxColumn();
            colTiempo.Name = "colTiempo";
            colTiempo.HeaderText = "Tiempo de parada (horas)";
            colTiempo.Width = 130;
            dtgAcciones.Columns.Add(colTiempo);

            dtgAcciones.DataError += (s, ev) => { ev.ThrowException = false; };
        }

        private void CargarCombos()
        {
            cargando = true;
            cmbAnalisis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbAnalisis.DataSource = logAnalisisFalla3.Instancia.ListarAnalisisFalla();
            cmbAnalisis.DisplayMember = "Descripcion";
            cmbAnalisis.ValueMember = "AnalisisdeFallasID";

            cmbEquipo.DataSource = logEquipo.Instancia.ListarEquipo();
            cmbEquipo.DisplayMember = "Nombre";
            cmbEquipo.ValueMember = "EquipoID";

            cmbPrioridad.Items.Clear();
            cmbPrioridad.Items.AddRange(new object[] { "Alta", "Media", "Baja" });

            cmbAnalisis.SelectedIndex = -1;
            cmbEquipo.SelectedIndex = -1;
            cmbPrioridad.SelectedIndex = -1;
            dtmFecha.Value = DateTime.Today;
            cargando = false;
        }

        private void cmbAnalisis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            entAnalisisFalla2 a = cmbAnalisis.SelectedItem as entAnalisisFalla2;
            if (a != null) cmbEquipo.SelectedValue = a.EquipoID;
            ActualizarEstado();
        }

        private void cmbEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            CargarComponentes();
            ActualizarEstado();
        }

        // Llena el combo de la columna "Componente" con los del equipo elegido
        private void CargarComponentes()
        {
            dtgAcciones.Rows.Clear();
            DataGridViewComboBoxColumn col = (DataGridViewComboBoxColumn)dtgAcciones.Columns["colComponente"];
            col.DataSource = null;

            entEquipo2 eq = cmbEquipo.SelectedItem as entEquipo2;
            if (eq == null) return;
            try
            {
                col.DisplayMember = "Nombre";
                col.ValueMember = "ComponenteID";
                col.DataSource = logComponente3.Instancia.ListarComponentePorEquipo(eq.EquipoID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar componentes.\n" + ex.Message);
            }
        }

        // Sin equipo + análisis: se ve la advertencia y se bloquea lo demás
        private void ActualizarEstado()
        {
            bool listo = (cmbAnalisis.SelectedItem is entAnalisisFalla2) && (cmbEquipo.SelectedItem is entEquipo2);
            lblAdvertencia.Visible = !listo;
            dtgAcciones.Enabled = listo;
            txtObservacion.Enabled = listo;
            btnRegistrar.Enabled = listo;
            btnGrabarPlan.Enabled = listo;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string texto = txtObservacion.Text.Trim();
            if (texto.Length == 0) { MessageBox.Show("Escriba la observación de ajustes."); return; }
            if (texto.Length > 300) { MessageBox.Show("Máximo 300 caracteres."); return; }

            entObservacionAjuste2 o = new entObservacionAjuste2();
            o.Descripcion = texto;
            observaciones.Add(o);
            txtObservacion.Clear();
            MessageBox.Show("Observación registrada. Total en este plan: " + observaciones.Count);
        }

        private void btnGrabarPlan_Click(object sender, EventArgs e)
        {
            try
            {
                dtgAcciones.EndEdit();
                entAnalisisFalla2 a = cmbAnalisis.SelectedItem as entAnalisisFalla2;
                entEquipo2 eq = cmbEquipo.SelectedItem as entEquipo2;
                if (a == null || eq == null)
                    throw new Exception("Seleccione un equipo y un análisis de falla para continuar.");

                entPlanMantenimiento2 plan = new entPlanMantenimiento2();
                plan.AnalisisdeFallasID = a.AnalisisdeFallasID;
                plan.EquipoID = eq.EquipoID;
                plan.Prioridad = cmbPrioridad.SelectedItem == null ? "" : cmbPrioridad.SelectedItem.ToString();
                plan.FechaRegistro = dtmFecha.Value.Date;

                foreach (DataGridViewRow fila in dtgAcciones.Rows)
                {
                    if (fila.IsNewRow) continue;
                    object comp = fila.Cells["colComponente"].Value;
                    if (comp == null)
                        throw new Exception("En la fila " + (fila.Index + 1) + " falta elegir el componente.");

                    decimal tiempo;
                    if (!decimal.TryParse(Convert.ToString(fila.Cells["colTiempo"].Value), out tiempo))
                        throw new Exception("El tiempo de la fila " + (fila.Index + 1) + " no es un número (en horas, ej. 1.5).");

                    entPlanComponente2 pc = new entPlanComponente2();
                    pc.ComponenteID = Convert.ToInt32(comp);
                    pc.AccionPreventiva = Convert.ToString(fila.Cells["colAccion"].Value) ?? "";
                    pc.AccionPreventiva = pc.AccionPreventiva.Trim();
                    pc.TiempoParadaHoras = tiempo;
                    plan.Acciones.Add(pc);
                }
                plan.Observaciones = observaciones;

                int id = logPlanMantenimiento3.Instancia.RegistrarPlan(plan);
                MessageBox.Show("Plan N° " + id + " registrado correctamente.", "Confirmación");
                NuevoPlan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo grabar el plan");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            using (frmConsultarPlanes f = new frmConsultarPlanes())
            {
                f.ShowDialog();
            }
        }

        private void NuevoPlan()
        {
            cargando = true;
            cmbAnalisis.SelectedIndex = -1;
            cmbEquipo.SelectedIndex = -1;
            cmbPrioridad.SelectedIndex = -1;
            cargando = false;

            dtgAcciones.Rows.Clear();
            ((DataGridViewComboBoxColumn)dtgAcciones.Columns["colComponente"]).DataSource = null;
            observaciones.Clear();
            txtObservacion.Clear();
            dtmFecha.Value = DateTime.Today;
            ActualizarEstado();
        }

        private void btnNuevoPlan_Click_1(object sender, EventArgs e)
        {
            NuevoPlan();
        }
    }
}