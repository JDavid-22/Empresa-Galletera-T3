using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaLogica.CierreOT;

namespace T3_EmpresaGalletera.CierreOT
{
    internal sealed class frmOrdenSalida : Bandeja
    {
        private readonly ComboBox pedidos = Selector(240);
        private readonly DataGridView detalle = Grilla();
        private readonly TextBox nota = new TextBox { MaxLength = 200, Width = 380 };
        private readonly Button despachar;
        private int? Pedido => (pedidos.SelectedItem as DataRowView)?.Row.Field<int>("Id");

        public frmOrdenSalida() : base("Almacen")
        {
            Fila(Barra(Etiqueta("Pedido vinculado"), pedidos));
            Fila(detalle, 100);
            Fila(aviso);
            despachar = Boton("Confirmar preparación y entrega", Despachar);
            Fila(Barra(Etiqueta("Observación"), nota, despachar));
            pedidos.DisplayMember = "Codigo";
            pedidos.SelectedIndexChanged += (s, e) => { if (!cargando) Ejecutar(Preparar); };
            detalle.CellEndEdit += (s, e) => Evaluar();
            detalle.DataError += (s, e) => { e.ThrowException = false; aviso.Text = "Use cantidades enteras."; };
        }

        protected override void CargarSeleccion()
        {
            despachar.Enabled = false;
            nota.Clear();
            cargando = true;
            try { pedidos.DataSource = OT == null ? null : logOrdenSalida.Instancia.Pedidos(OT.Origen); }
            finally { cargando = false; }
            Preparar();
        }

        private void Preparar()
        {
            despachar.Enabled = false;
            detalle.DataSource = null;
            if (OT == null) { aviso.Text = "No hay OT activas para despacho."; return; }
            if ((pedidos.SelectedItem as DataRowView)?.Row.Field<string>("Estado") == "En espera de compra")
            { aviso.Text = "El pedido está en espera de compra y carece de reserva disponible."; aviso.ForeColor = Color.Firebrick; return; }
            if (Pedido == null && OT.LocalID != 0) { aviso.Text = "La OT ya fue despachada."; return; }
            var tabla = logOrdenSalida.Instancia.Preparacion(OT.Origen, Pedido);
            if (!Pedido.HasValue) tabla.Columns["Cantidad"].ReadOnly = false;
            Vincular(detalle, tabla, Pedido.HasValue ? null : "Cantidad");
            Evaluar();
        }

        private void Evaluar()
        {
            var tabla = detalle.DataSource as DataTable;
            if (tabla == null) return;
            bool falta = false, seleccionado = false;
            foreach (DataGridViewRow fila in detalle.Rows)
            {
                var r = ((DataRowView)fila.DataBoundItem).Row;
                int n = r.Field<int?>("Cantidad") ?? 0;
                bool invalido = n < 0 || (n > 0 && (n > (long)r["Disponible"] || r.IsNull("Costo")));
                seleccionado |= n > 0;
                falta |= invalido;
                fila.DefaultCellStyle.ForeColor = invalido ? Color.Firebrick : SystemColors.ControlText;
            }
            despachar.Enabled = seleccionado && !falta;
            aviso.ForeColor = falta ? Color.Firebrick : SystemColors.ControlText;
            aviso.Text = falta ? "Despacho bloqueado. Revise el stock disponible y el costo de los componentes marcados." :
                Pedido.HasValue ? "Cantidades reservadas en OrdenPedido." : "Salida manual: ingrese la cantidad a entregar de cada componente.";
        }

        private void Despachar()
        {
            var lineas = Cantidades(detalle, "Cantidad");
            Evaluar();
            if (!despachar.Enabled) return;
            if (MessageBox.Show(this, "¿Confirmar la entrega y descontar el inventario?", "Orden de salida",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int numero = logOrdenSalida.Instancia.Despachar(OT, Pedido, lineas, nota.Text.Trim());
            MessageBox.Show(this, "Orden de salida registrada: " + numero);
            Recargar();
        }
    }
}
