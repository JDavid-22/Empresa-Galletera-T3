using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad.CierreOT;
using CapaLogica.CierreOT;

namespace T3_EmpresaGalletera.CierreOT
{
    internal abstract class Bandeja : UserControl
    {
        private readonly string area;
        private readonly TableLayoutPanel panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
        private readonly ComboBox ordenes = Selector(410);
        protected readonly Label aviso = new Label { AutoSize = true, Padding = new Padding(2, 4, 2, 4) };
        protected entOrdenTrabajoCierre OT => ordenes.SelectedItem as entOrdenTrabajoCierre;
        protected bool cargando;

        protected Bandeja(string area)
        {
            this.area = area;
            Dock = DockStyle.Fill;
            Padding = new Padding(9);
            Controls.Add(panel);
            Fila(Barra(Etiqueta("Orden de trabajo"), ordenes, Boton("Actualizar", Recargar)));
            ordenes.SelectedIndexChanged += (s, e) => { if (!cargando) Ejecutar(CargarSeleccion); };
        }

        internal void Recargar() => Ejecutar(() =>
        {
            var id = OT?.Origen;
            var lista = logCierreOT.Instancia.Bandeja(area);
            cargando = true;
            try
            {
                ordenes.DataSource = lista;
                var anterior = lista.Find(o => o.Origen == id);
                if (anterior != null) ordenes.SelectedItem = anterior;
            }
            finally { cargando = false; }
            CargarSeleccion();
        });

        protected abstract void CargarSeleccion();

        protected void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception ex)
            {
                aviso.ForeColor = Color.Firebrick;
                aviso.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "Cierre de OT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected static ComboBox Selector(int ancho) => new ComboBox { Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList };
        protected static Label Etiqueta(string texto) => new Label { Text = texto, AutoSize = true, Margin = new Padding(3, 6, 3, 3) };
        protected Button Boton(string texto, Action accion)
        {
            var boton = new Button { Text = texto, AutoSize = true };
            boton.Click += (s, e) => Ejecutar(accion);
            return boton;
        }

        protected static DataGridView Grilla() => new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, ReadOnly = true, RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.CellSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells };

        protected static FlowLayoutPanel Barra(params Control[] controles)
        {
            var fila = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            fila.Controls.AddRange(controles);
            return fila;
        }

        protected void Fila(Control control, float peso = 0)
        {
            int fila = panel.RowCount++;
            panel.RowStyles.Add(peso > 0 ? new RowStyle(SizeType.Percent, peso) : new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(control, 0, fila);
        }

        protected static void Vincular(DataGridView grilla, DataTable tabla, string editable = null)
        {
            grilla.DataSource = tabla;
            grilla.ReadOnly = editable == null;
            foreach (DataGridViewColumn c in grilla.Columns)
            {
                c.ReadOnly = c.DataPropertyName != editable;
                c.Visible = c.DataPropertyName != "Id";
                if (!c.ReadOnly) c.DefaultCellStyle.BackColor = Color.LightYellow;
            }
        }

        protected static List<entCantidad> Cantidades(DataGridView grilla, string columna)
        {
            if (!grilla.EndEdit()) throw new ArgumentException("Revise las cantidades ingresadas.");
            var tabla = (DataTable)grilla.DataSource;
            ((CurrencyManager)grilla.BindingContext[tabla]).EndCurrentEdit();
            var lista = new List<entCantidad>();
            foreach (DataRow r in tabla.Rows)
            {
                int n = r.IsNull(columna) ? 0 : Convert.ToInt32(r[columna]);
                if (n < 0) throw new ArgumentException("Las cantidades deben ser positivas.");
                if (n > 0) lista.Add(new entCantidad { Id = (int)r["Id"], Cantidad = n });
            }
            return lista;
        }
    }
}
