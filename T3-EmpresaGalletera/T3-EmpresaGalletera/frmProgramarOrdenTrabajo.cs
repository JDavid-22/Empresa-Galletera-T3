using CapaEntidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace T3_EmpresaGalletera
{
    public partial class frmProgramarOrdenTrabajo : Form
    {
        private Boolean cargando = false;
        private entTecnico tecnicoSeleccionado = null;
        private int idTecnicoAsignado = 0;


        public frmProgramarOrdenTrabajo()
        {
            InitializeComponent();
            ConfigurarControles();
            ConfigurarEventos();
            cargarDatosIniciales();
            LimpiarFormulario();
        }

        private void ConfigurarControles()
        {
            // los combos solo permiten elegir, no escribir
            cbbTipoOT.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbPlanMantenimiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;

            txtTecnicoAsignado.ReadOnly = true;

            lblTecnicoOcupado.Visible = false;
            lblTecnicoOcupado.ForeColor = Color.Firebrick;

            ConfigurarGrid(dgvOperacionEquipo);
            ConfigurarGrid(dgvTecnicos);
            ConfigurarGrid(dgvOperacionesCorrectivas);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void ConfigurarGrid(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowHeadersVisible = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true;
        }

        private void ConfigurarEventos()
        {
            cbbTipoOT.SelectedIndexChanged += cbbTipoOT_SelectedIndexChanged;
            cbbPlanMantenimiento.SelectedIndexChanged += cbbPlanMantenimiento_SelectedIndexChanged;
            cbbEspecialidad.SelectedIndexChanged += cbbEspecialidad_SelectedIndexChanged;
            dgvTecnicos.CellClick += dgvTecnicos_CellClick;
            dtpFecha.ValueChanged += reverificarTecnico;
            txtHoraInicio.Leave += reverificarTecnico;
            txtHoraFin.Leave += reverificarTecnico;
            btnGrabarOT.Click += btnGrabarOT_Click;
            btnCancelar.Click += btnCancelar_Click;
        }

        ////////////////////carga de datos
        private void cargarDatosIniciales()
        {
            try
            {
                cargando = true;
                cargarTiposOT();
                cargarPlanes();
                cargarEquipos();
                cargarOperacionesCorrectivas();
                cargarEspecialidades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos: " + ex.Message, "Programar orden de trabajo",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cargando = false;
            }
        }

        private void cargarTiposOT()
        {
            cbbTipoOT.DisplayMember = "nombre";
            cbbTipoOT.ValueMember = "idTipoOrdenTrabajo";
            cbbTipoOT.DataSource = logTipoOrdenTrabajo.Instancia.ListarTipoOrdenTrabajo();
            cbbTipoOT.SelectedIndex = -1;
        }

        // solo planes vigentes (los que se pueden programar)
        private void cargarPlanes()
        {
            Boolean estabaCargando = cargando;
            cargando = true;
            cbbPlanMantenimiento.DisplayMember = "nombre";
            cbbPlanMantenimiento.ValueMember = "idPlanMantenimiento";
            cbbPlanMantenimiento.DataSource = logPlanMantenimiento.Instancia.ListarPlanVigente();
            cbbPlanMantenimiento.SelectedIndex = -1;
            cargando = estabaCargando;
        }

        private void cargarEquipos()
        {
            cbbEquipo.DisplayMember = "nombre";
            cbbEquipo.ValueMember = "idEquipo";
            cbbEquipo.DataSource = logEquipo.Instancia.ListarEquipo();
            cbbEquipo.SelectedIndex = -1;
        }

        // grilla de operaciones con una columna de casillas para elegir las correctivas
        private void cargarOperacionesCorrectivas()
        {
            if (!dgvOperacionesCorrectivas.Columns.Contains("colSeleccionar"))
            {
                DataGridViewCheckBoxColumn colSel = new DataGridViewCheckBoxColumn();
                colSel.Name = "colSeleccionar";
                colSel.HeaderText = "Elegir";
                colSel.FillWeight = 20;
                dgvOperacionesCorrectivas.Columns.Add(colSel);
            }

            dgvOperacionesCorrectivas.DataSource = logOperacion.Instancia.ListarOperacion();

            dgvOperacionesCorrectivas.ReadOnly = false;
            foreach (DataGridViewColumn col in dgvOperacionesCorrectivas.Columns)
            {
                col.ReadOnly = (col.Name != "colSeleccionar");
            }
            ocultarColumnas(dgvOperacionesCorrectivas, "idOperacion", "estOperacion", "descripcion");
            ponerTitulo(dgvOperacionesCorrectivas, "nombre", "Operaciones correctivas");
            ponerTitulo(dgvOperacionesCorrectivas, "duracionEstimadaMin", "Duración (min)");
        }

        private void cargarEspecialidades()
        {
            cbbEspecialidad.DisplayMember = "";
            cbbEspecialidad.ValueMember = "";
            cbbEspecialidad.DataSource = logTecnico.Instancia.ListarEspecialidades();
            cbbEspecialidad.SelectedIndex = -1;
        }

        private void cbbTipoOT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;

            entTipoOrdenTrabajo tipo = cbbTipoOT.SelectedItem as entTipoOrdenTrabajo;
            Boolean esPreventiva = esTipoPreventiva(tipo);
            Boolean esCorrectiva = esTipoCorrectiva(tipo);

            // si no hay planes vigentes no se puede programar una preventiva
            if (esPreventiva && cbbPlanMantenimiento.Items.Count == 0)
            {
                MessageBox.Show("No hay planes de mantenimiento vigentes. Registre un plan en la planificación de acciones preventivas.",
                                "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbTipoOT.SelectedIndex = -1;
                return;
            }

            grbOTPreventiva.Enabled = esPreventiva;
            grbOTCorrectiva.Enabled = esCorrectiva;

            // se limpia lo del tipo que quedó desactivado
            if (!esPreventiva) limpiarPreventiva();
            if (!esCorrectiva) limpiarCorrectiva();
        }

        private void cbbPlanMantenimiento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;

            entPlanMantenimiento plan = cbbPlanMantenimiento.SelectedItem as entPlanMantenimiento;
            if (plan == null)
            {
                dgvOperacionEquipo.DataSource = null;
                return;
            }

            try
            {
                dgvOperacionEquipo.DataSource = logPlanMantenimiento.Instancia.ListarDetallePlan(plan.idPlanMantenimiento);
                ocultarColumnas(dgvOperacionEquipo, "idDetallePlanMantenimiento", "idPlanMantenimiento", "idOperacion", "idEquipo");
                ponerTitulo(dgvOperacionEquipo, "operacion", "Operación");
                ponerTitulo(dgvOperacionEquipo, "duracionEstimadaMin", "Duración (min)");
                ponerTitulo(dgvOperacionEquipo, "codigoEquipo", "Código equipo");
                ponerTitulo(dgvOperacionEquipo, "equipo", "Equipo");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;

            string especialidad = cbbEspecialidad.SelectedItem as string;
            if (especialidad == null)
            {
                dgvTecnicos.DataSource = null;
                return;
            }

            try
            {
                dgvTecnicos.DataSource = logTecnico.Instancia.ListarTecnicoPorEspecialidad(especialidad);
                ocultarColumnas(dgvTecnicos, "idTecnico", "estTecnico", "nombreCompleto");
                ponerTitulo(dgvTecnicos, "nombres", "Nombres");
                ponerTitulo(dgvTecnicos, "apellidos", "Apellidos");
                ponerTitulo(dgvTecnicos, "dni", "DNI");
                ponerTitulo(dgvTecnicos, "especialidad", "Especialidad");
                ponerTitulo(dgvTecnicos, "telefono", "Teléfono");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTecnicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            entTecnico tec = dgvTecnicos.Rows[e.RowIndex].DataBoundItem as entTecnico;
            if (tec == null) return;

            TimeSpan horaInicio, horaFin;
            if (!leerHoras(out horaInicio, out horaFin))
            {
                advertencia("Primero ingrese la hora de inicio y de fin en formato HH:mm (por ejemplo 08:00).");
                return;
            }
            if (horaFin <= horaInicio)
            {
                advertencia("La hora de fin debe ser mayor que la hora de inicio.");
                return;
            }

            tecnicoSeleccionado = tec;
            verificarTecnico(horaInicio, horaFin);
        }

        // si cambia la fecha o la hora se vuelve a verificar al técnico elegido
        private void reverificarTecnico(object sender, EventArgs e)
        {
            if (cargando || tecnicoSeleccionado == null) return;

            TimeSpan horaInicio, horaFin;
            if (leerHoras(out horaInicio, out horaFin) && horaFin > horaInicio)
            {
                verificarTecnico(horaInicio, horaFin);
            }
        }

        private void verificarTecnico(TimeSpan horaInicio, TimeSpan horaFin)
        {
            try
            {
                Boolean disponible = logTecnico.Instancia.VerificarDisponibilidadTecnico(
                    tecnicoSeleccionado.idTecnico, dtpFecha.Value.Date, horaInicio, horaFin);

                if (disponible)
                {
                    idTecnicoAsignado = tecnicoSeleccionado.idTecnico;
                    txtTecnicoAsignado.Text = tecnicoSeleccionado.nombreCompleto;
                    lblTecnicoOcupado.Visible = false;
                }
                else
                {
                    // técnico ocupado: se muestra la alerta y se debe elegir otro
                    idTecnicoAsignado = 0;
                    txtTecnicoAsignado.Clear();
                    lblTecnicoOcupado.Text = tecnicoSeleccionado.nombreCompleto +
                        " está ocupado en esa fecha y horario. Seleccione otro técnico.";
                    lblTecnicoOcupado.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGrabarOT_Click(object sender, EventArgs e)
        {

            try
            {
                dgvOperacionesCorrectivas.EndEdit();

                entTipoOrdenTrabajo tipo = cbbTipoOT.SelectedItem as entTipoOrdenTrabajo;
                if (tipo == null)
                {
                    advertencia("Seleccione el tipo de orden de trabajo.");
                    return;
                }

                TimeSpan horaInicio, horaFin;
                if (!leerHoras(out horaInicio, out horaFin))
                {
                    advertencia("Ingrese la hora de inicio y de fin en formato HH:mm (por ejemplo 08:00).");
                    return;
                }

                if (idTecnicoAsignado == 0 && lblTecnicoOcupado.Visible)
                {
                    advertencia("El técnico seleccionado está ocupado. Seleccione otro técnico.");
                    return;
                }

                entOrdenTrabajo ot = new entOrdenTrabajo();
                ot.idTipoOrdenTrabajo = tipo.idTipoOrdenTrabajo;
                ot.fechaProgramada = dtpFecha.Value.Date;
                ot.horaInicio = horaInicio;
                ot.horaFin = horaFin;

                List<entTecnicoOrdenTrabajo> tecnicos = new List<entTecnicoOrdenTrabajo>();
                if (idTecnicoAsignado > 0)
                {
                    entTecnicoOrdenTrabajo t = new entTecnicoOrdenTrabajo();
                    t.idTecnico = idTecnicoAsignado;
                    tecnicos.Add(t);
                }

                int idOrden;
                if (esTipoPreventiva(tipo))
                {
                    entPlanMantenimiento plan = cbbPlanMantenimiento.SelectedItem as entPlanMantenimiento;
                    entOrdenTrabajoPreventiva pre = new entOrdenTrabajoPreventiva();
                    pre.idPlanMantenimiento = (plan != null) ? plan.idPlanMantenimiento : 0;

                    idOrden = logOrdenTrabajo.Instancia.RegistrarOrdenPreventiva(ot, pre, tecnicos);
                }
                else if (esTipoCorrectiva(tipo))
                {
                    entEquipo equipo = cbbEquipo.SelectedItem as entEquipo;
                    entOrdenTrabajoCorrectiva cor = new entOrdenTrabajoCorrectiva();
                    cor.idEquipo = (equipo != null) ? equipo.idEquipo : 0;
                    cor.motivo = rtbMotivo.Text;

                    List<entDetalleOrdenTrabajo> operaciones = obtenerOperacionesMarcadas();

                    idOrden = logOrdenTrabajo.Instancia.RegistrarOrdenCorrectiva(ot, cor, operaciones, tecnicos);
                }
                else
                {
                    advertencia("El tipo seleccionado debe ser Preventiva o Correctiva.");
                    return;
                }

                MessageBox.Show("Orden de trabajo N° " + idOrden + " registrada correctamente.",
                                "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                cargarPlanes(); // el plan programado ya no está vigente
            }
            catch (ArgumentException ex)
            {
                // validaciones de la capa lógica
                advertencia(ex.Message);
            }
            catch (Exception ex)
            {
                // errores del servidor (cruce de horario, plan no vigente, etc.)
                MessageBox.Show(ex.Message, "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
        ////////////////////limpieza
        private void LimpiarFormulario()
        {
            cargando = true;

            cbbTipoOT.SelectedIndex = -1;
            limpiarPreventiva();
            limpiarCorrectiva();
            grbOTPreventiva.Enabled = false;
            grbOTCorrectiva.Enabled = false;

            dtpFecha.Value = DateTime.Today;
            txtHoraInicio.Clear();
            txtHoraFin.Clear();

            cbbEspecialidad.SelectedIndex = -1;
            dgvTecnicos.DataSource = null;
            quitarTecnico();

            cargando = false;
        }

        private void limpiarPreventiva()
        {
            Boolean estabaCargando = cargando;
            cargando = true;
            cbbPlanMantenimiento.SelectedIndex = -1;
            dgvOperacionEquipo.DataSource = null;
            cargando = estabaCargando;
        }

        private void limpiarCorrectiva()
        {
            Boolean estabaCargando = cargando;
            cargando = true;
            cbbEquipo.SelectedIndex = -1;
            rtbMotivo.Clear();
            foreach (DataGridViewRow fila in dgvOperacionesCorrectivas.Rows)
            {
                fila.Cells["colSeleccionar"].Value = false;
            }
            cargando = estabaCargando;
        }

        private void quitarTecnico()
        {
            tecnicoSeleccionado = null;
            idTecnicoAsignado = 0;
            txtTecnicoAsignado.Clear();
            lblTecnicoOcupado.Visible = false;
        }

        ////////////////////auxiliares
        private Boolean esTipoPreventiva(entTipoOrdenTrabajo tipo)
        {
            return tipo != null && tipo.nombre.IndexOf("prevent", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private Boolean esTipoCorrectiva(entTipoOrdenTrabajo tipo)
        {
            return tipo != null && tipo.nombre.IndexOf("correct", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // lee las horas escritas como HH:mm
        private Boolean leerHoras(out TimeSpan horaInicio, out TimeSpan horaFin)
        {
            string[] formatos = { @"h\:mm", @"hh\:mm" };
            Boolean okInicio = TimeSpan.TryParseExact(txtHoraInicio.Text.Trim(), formatos, CultureInfo.InvariantCulture, out horaInicio);
            Boolean okFin = TimeSpan.TryParseExact(txtHoraFin.Text.Trim(), formatos, CultureInfo.InvariantCulture, out horaFin);
            return okInicio && okFin;
        }

        private List<entDetalleOrdenTrabajo> obtenerOperacionesMarcadas()
        {
            List<entDetalleOrdenTrabajo> lista = new List<entDetalleOrdenTrabajo>();
            foreach (DataGridViewRow fila in dgvOperacionesCorrectivas.Rows)
            {
                Boolean marcada = Convert.ToBoolean(fila.Cells["colSeleccionar"].Value);
                entOperacion op = fila.DataBoundItem as entOperacion;
                if (marcada && op != null)
                {
                    entDetalleOrdenTrabajo d = new entDetalleOrdenTrabajo();
                    d.idOperacion = op.idOperacion;
                    lista.Add(d);
                }
            }
            return lista;
        }

        private void ocultarColumnas(DataGridView dgv, params string[] columnas)
        {
            foreach (string c in columnas)
            {
                if (dgv.Columns.Contains(c)) dgv.Columns[c].Visible = false;
            }
        }

        private void ponerTitulo(DataGridView dgv, string columna, string titulo)
        {
            if (dgv.Columns.Contains(columna)) dgv.Columns[columna].HeaderText = titulo;
        }

        private void advertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "Programar orden de trabajo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
