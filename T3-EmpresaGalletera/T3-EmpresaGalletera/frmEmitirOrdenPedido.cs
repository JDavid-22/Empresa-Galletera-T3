using System;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad.OrdenPedido;
using CapaLogica.OrdenPedido;

namespace T3_EmpresaGalletera.OrdenPedido
{
    public partial class frmEmitirOrdenPedido : Form
    {
        private readonly logOrdenPedido logica = logOrdenPedido.Instancia;
        private entOrdenPedido pedido;

        public frmEmitirOrdenPedido()
        {
            InitializeComponent();
            ConfigurarEventos();
            pestanas.TabPages.Remove(pagPedido);
        }

        private void ConfigurarEventos()
        {
            btnSinComponentes.Click += btnSinComponentes_Click;
            btnQuitar.Click += btnQuitar_Click;
            this.Shown += frmEmitirOrdenPedido_Shown;
            btnActualizarOT.Click += btnActualizarOT_Click;
            btnProgramar.Click += btnProgramar_Click;
            btnStock.Click += btnStock_Click;
            btnAgregar.Click += btnAgregar_Click;
            btnConfirmar.Click += btnConfirmar_Click;
            btnActualizarBandeja.Click += btnActualizarBandeja_Click;
            cboComponente.SelectedIndexChanged += cboComponente_SelectedIndexChanged;
            btnCancelar.Click += btnCancelar_Click;
            pestanas.SelectedIndexChanged += pestanas_SelectedIndexChanged;
        }

        private void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarOrdenes()
        {
            var ordenes = logOrdenTrabajoPedido.Instancia.ListarOrdenes();
            dgvOrdenes.DataSource = ordenes;
            btnProgramar.Enabled = btnSinComponentes.Enabled = ordenes.Count > 0;
            lblOT.Text = ordenes.Count == 0 ? "No hay órdenes de trabajo asignadas." :
                "Seleccione la OT que desea atender.";
        }

        private void CargarBandeja()
        {
            var avisos = logSolicitudReprogramacion.Instancia.ListarReprogramaciones();
            dgvAvisos.DataSource = avisos;
            lblBandeja.Text = "Solicitudes pendientes de reprogramación: " + avisos.Rows.Count;
        }

        private entOrdenTrabajoPedido OrdenSeleccionada()
        {
            var ot = dgvOrdenes.CurrentRow?.DataBoundItem as entOrdenTrabajoPedido;
            if (ot == null) throw new InvalidOperationException("Seleccione una orden de trabajo.");
            return ot;
        }

        private void AbrirPedido()
        {
            var ot = OrdenSeleccionada();
            if (pedido != null && pedido.OT.Id == ot.Id)
            {
                pestanas.SelectedTab = pagPedido;
                return;
            }
            if (pedido != null && !Confirmar("¿Descartar el pedido en edición y atender esta OT?")) return;
            var componentes = logComponente.Instancia.ListarComponentes();
            pedido = new entOrdenPedido { OT = ot };
            if (!pestanas.TabPages.Contains(pagPedido)) pestanas.TabPages.Insert(1, pagPedido);
            pestanas.SelectedTab = pagPedido;
            lblEquipo.Text = ot.Codigo + "  ·  " + ot.Equipo + "  ·  " + ot.Mantenimiento + "  ·  " + ot.Fecha.ToString("g");
            dgvDetalle.DataSource = pedido.Detalle;
            cboComponente.DataSource = componentes;
            MostrarStock();
            nudCantidad.Value = 1;
            txtObservacion.Clear();
            txtMotivo.Clear();
            dtpFecha.Value = (ot.Fecha > DateTime.Now ? ot.Fecha : DateTime.Now).AddDays(1);
            RevisarDetalle();
        }

        private void MostrarStock()
        {
            var c = cboComponente.SelectedItem as entComponente;
            btnAgregar.Enabled = c != null;
            lblStock.Text = c == null ? "No hay componentes en el catálogo." :
                "Stock físico: " + c.Stock + "   ·   Disponible para reservar: " + c.Disponible + " " + c.Unidad;
        }

        private void ActualizarDisponibilidad()
        {
            var componentes = logComponente.Instancia.ListarComponentes();
            var seleccionado = cboComponente.SelectedItem as entComponente;
            cboComponente.DataSource = componentes;
            if (seleccionado != null)
                cboComponente.SelectedItem = componentes.Find(c => c.Id == seleccionado.Id);
            foreach (var linea in pedido.Detalle)
                linea.Disponible = componentes.Find(c => c.Id == linea.Id)?.Disponible ?? 0;
            MostrarStock();
            RevisarDetalle();
        }

        private void Agregar()
        {
            var c = cboComponente.SelectedItem as entComponente;
            if (c == null) return;
            var linea = pedido.Detalle.FirstOrDefault(d => d.Id == c.Id);
            if (linea == null)
            {
                linea = new entDetallePedido { Id = c.Id, Componente = c.ToString(), Disponible = c.Disponible };
                pedido.Detalle.Add(linea);
            }
            linea.Cantidad = Decimal.ToInt32(nudCantidad.Value);
            RevisarDetalle();
        }

        private void RevisarDetalle()
        {
            pedido.Detalle.ResetBindings();
            bool falta = logica.RequiereCompra(pedido);
            datosCompra.Visible = falta;
            btnConfirmar.Enabled = btnQuitar.Enabled = pedido.Detalle.Count > 0;
            btnConfirmar.Text = falta ? "Solicitar compra y reprogramación" : "Emitir pedido y reservar";
            lblDisponibilidad.Text = pedido.Detalle.Count == 0 ? "Agregue los componentes requeridos." :
                falta ? "Stock insuficiente. Revise los faltantes e indique el motivo y la nueva fecha." :
                "Hay disponibilidad para reservar todos los componentes.";
        }

        private bool Confirmar(string pregunta)
        {
            return MessageBox.Show(this, pregunta, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes;
        }

        private void CerrarPedido()
        {
            pedido = null;
            dgvDetalle.DataSource = null;
            pestanas.SelectedTab = pagOrdenes;
            pestanas.TabPages.Remove(pagPedido);
        }

        private void Registrar()
        {
            bool compra = logica.RequiereCompra(pedido);
            pedido.Observacion = txtObservacion.Text.Trim();
            pedido.Motivo = compra ? txtMotivo.Text.Trim() : null;
            pedido.NuevaFecha = compra ? dtpFecha.Value : (DateTime?)null;
            if (!Confirmar(compra ? "¿Generar las solicitudes de compra y reprogramación?" :
                "¿Emitir la orden y reservar estas unidades?")) return;
            string resultado = logica.Registrar(pedido);
            CerrarPedido();
            MessageBox.Show(this, resultado + (compra ? "\nLa reprogramación está en la bandeja del jefe de Mantenimiento." :
                "\nLas unidades quedaron reservadas."), "Orden registrada");
        }

        private void btnSinComponentes_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                var ot = OrdenSeleccionada();
                if (!Confirmar("¿Finalizar la atención de " + ot.Codigo + " sin emitir una orden de pedido?")) return;
                if (pedido?.OT.Id == ot.Id) CerrarPedido();
                lblOT.Text = ot.Codigo + " · Atención finalizada sin emitir pedido.";
            });
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            var linea = dgvDetalle.CurrentRow?.DataBoundItem as entDetallePedido;
            if (linea == null) return;
            pedido.Detalle.Remove(linea);
            RevisarDetalle();
        }

        private void frmEmitirOrdenPedido_Shown(object sender, EventArgs e) => Ejecutar(CargarOrdenes);
        private void btnActualizarOT_Click(object sender, EventArgs e) => Ejecutar(CargarOrdenes);
        private void btnProgramar_Click(object sender, EventArgs e) => Ejecutar(AbrirPedido);
        private void btnStock_Click(object sender, EventArgs e) => Ejecutar(ActualizarDisponibilidad);
        private void btnAgregar_Click(object sender, EventArgs e) => Agregar();
        private void btnConfirmar_Click(object sender, EventArgs e) => Ejecutar(Registrar);
        private void btnActualizarBandeja_Click(object sender, EventArgs e) => Ejecutar(CargarBandeja);
        private void cboComponente_SelectedIndexChanged(object sender, EventArgs e) => MostrarStock();
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (Confirmar("¿Descartar el pedido en edición?")) CerrarPedido();
        }

        private void pestanas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pestanas.SelectedTab == pagBandeja) Ejecutar(CargarBandeja);
        }
    }
}
