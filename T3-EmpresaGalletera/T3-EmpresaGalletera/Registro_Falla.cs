using CapaEntidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Analisis_Fallas
{
    public partial class Registro_Falla : Form
    {
        private EntIncidencias incidenciaElegida;
        private EntEquipos equipoElegido;
        private List<EntIncidencias> historial;

        public Registro_Falla()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LimpiarFormulario();
                lstIncidencias.DataSource = LogIncidencias.Instancia.ListarIncidencias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos:\n" + ex.Message);
            }
        }

        private void lstIncidencias_SelectedIndexChanged(object sender, EventArgs e)
        {
            EntIncidencias inc = lstIncidencias.SelectedItem as EntIncidencias;
            if (inc == null)
            {
                txtDetalle.Clear();
                return;
            }

            txtDetalle.Text =
                "Incidencia N° " + inc.IncidenciasID + Environment.NewLine +
                "Fecha y hora: " + inc.FechaHora.ToString("dd/MM/yyyy HH:mm") + Environment.NewLine +
                "Equipo: " + (string.IsNullOrEmpty(inc.NombreEquipo) ? "(sin equipo)" : inc.NombreEquipo) + Environment.NewLine +
                "Reportante: " + inc.Reportante + Environment.NewLine +
                "Prioridad: " + inc.Prioridad + Environment.NewLine +
                "Impacto en producción: " + inc.ImpactoProduccion + Environment.NewLine +
                "Estado: " + inc.Estado + Environment.NewLine + Environment.NewLine +
                "Descripción:" + Environment.NewLine + inc.Descripcion;
        }

        private void btnSeleccionar_Click_1(object sender, EventArgs e)
        {
            EntIncidencias inc = lstIncidencias.SelectedItem as EntIncidencias;
            if (inc == null)
            {
                MessageBox.Show("Seleccione una incidencia de la lista.");
                return;
            }
            if (inc.EquiposID == 0)
            {
                MessageBox.Show("Esta incidencia no tiene un equipo asignado.");
                return;
            }

            EntEquipos equipo = LogEquipos.Instancia.ListarEquipos()
                .FirstOrDefault(x => x.EquiposID == inc.EquiposID);
            if (equipo == null)
            {
                MessageBox.Show("No se encontró el equipo de esta incidencia.");
                return;
            }

            incidenciaElegida = inc;
            equipoElegido = equipo;
            historial = LogAnalisisFallas.Instancia.ObtenerHistorial(inc);

            int frecuencia = historial.Count;

            dataGridView2.DataSource = new[]
            {
                new { Codigo = equipo.codigo, Equipo = equipo.nombre,
                      Tipo = equipo.tipo, Ubicacion = equipo.ubicacion }
            }.ToList();

            txtRecurrencias.Text = frecuencia.ToString();
            txtUmbral.Text = LogAnalisisFallas.Instancia.ObtenerUmbral().ToString();
            txtNivel.Text = LogAnalisisFallas.Instancia.CalcularNivel(frecuencia);
            txtResultado.Text = LogAnalisisFallas.Instancia.CalcularResultado(frecuencia);
            txtEstado.Text = "Abierto";
            dtpFecha.Value = DateTime.Today;
            txtDescripcion.Text = inc.Descripcion;

            dgvFrecuenciaParadas.DataSource = historial
                .Select(h => new
                {
                    Fecha = h.FechaHora.ToString("dd/MM/yyyy"),
                    Descripcion = h.Descripcion
                })
                .ToList();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

        }

        private void LimpiarFormulario()
        {
            incidenciaElegida = null;
            equipoElegido = null;
            historial = null;

            txtCodigo.Text = "(automático)";
            txtResponsable.Clear();
            txtDescripcion.Clear();
            txtCausaRaiz.Clear();
            txtEstado.Clear();
            txtRecurrencias.Clear();
            txtUmbral.Clear();
            txtNivel.Clear();
            txtResultado.Clear();
            dtpFecha.Value = DateTime.Today;
            dataGridView2.DataSource = null;
            dgvFrecuenciaParadas.DataSource = null;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvFrecuenciaParadas_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            if (incidenciaElegida == null)
            {
                MessageBox.Show("Primero elija una incidencia y pulse \"Seleccionar incidencia\".");
                return;
            }

            try
            {
                EntAnalisisFallas a = new EntAnalisisFallas
                {
                    FechaAnalisis = dtpFecha.Value,
                    Responsable = txtResponsable.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    CausaRaiz = txtCausaRaiz.Text.Trim()
                };
                a.EquiposAfectados.Add(equipoElegido);
                a.IncidenciasRelacionadas.AddRange(historial);

                int codigo = LogAnalisisFallas.Instancia.RegistrarAnalisis(a);

                MessageBox.Show("Análisis registrado.\nCódigo: " + codigo +
                                "\nResultado: " + a.ResultadoAnalisis);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo registrar");
            }

        }
    }
}