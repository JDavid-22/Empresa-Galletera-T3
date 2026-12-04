using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace T3_EmpresaGalletera.OrdenPedido
{
    partial class frmEmitirOrdenPedido
    {
        private IContainer components = null;
        private TabControl pestanas;
        private TabPage pagOrdenes;
        private DataGridView dgvOrdenes;
        private FlowLayoutPanel accionesOT;
        private Button btnProgramar;
        private Button btnSinComponentes;
        private Button btnActualizarOT;
        private Label lblOT;
        private TabPage pagPedido;
        private DataGridView dgvDetalle;
        private FlowLayoutPanel accionesPedido;
        private Button btnConfirmar;
        private Button btnCancelar;
        private FlowLayoutPanel datosCompra;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private FlowLayoutPanel datosObservacion;
        private Label lblObservacion;
        private TextBox txtObservacion;
        private Label lblDisponibilidad;
        private FlowLayoutPanel accionesDetalle;
        private Button btnQuitar;
        private Button btnStock;
        private Label lblStock;
        private FlowLayoutPanel selector;
        private Label lblComponente;
        private ComboBox cboComponente;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnAgregar;
        private Label lblEquipo;
        private TabPage pagBandeja;
        private DataGridView dgvAvisos;
        private FlowLayoutPanel accionesBandeja;
        private Button btnActualizarBandeja;
        private Label lblBandeja;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pestanas = new System.Windows.Forms.TabControl();
            this.pagOrdenes = new System.Windows.Forms.TabPage();
            this.dgvOrdenes = new System.Windows.Forms.DataGridView();
            this.accionesOT = new System.Windows.Forms.FlowLayoutPanel();
            this.btnProgramar = new System.Windows.Forms.Button();
            this.btnSinComponentes = new System.Windows.Forms.Button();
            this.btnActualizarOT = new System.Windows.Forms.Button();
            this.lblOT = new System.Windows.Forms.Label();
            this.pagPedido = new System.Windows.Forms.TabPage();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.accionesPedido = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.datosCompra = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.datosObservacion = new System.Windows.Forms.FlowLayoutPanel();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.lblDisponibilidad = new System.Windows.Forms.Label();
            this.accionesDetalle = new System.Windows.Forms.FlowLayoutPanel();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.lblStock = new System.Windows.Forms.Label();
            this.selector = new System.Windows.Forms.FlowLayoutPanel();
            this.lblComponente = new System.Windows.Forms.Label();
            this.cboComponente = new System.Windows.Forms.ComboBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lblEquipo = new System.Windows.Forms.Label();
            this.pagBandeja = new System.Windows.Forms.TabPage();
            this.dgvAvisos = new System.Windows.Forms.DataGridView();
            this.accionesBandeja = new System.Windows.Forms.FlowLayoutPanel();
            this.btnActualizarBandeja = new System.Windows.Forms.Button();
            this.lblBandeja = new System.Windows.Forms.Label();
            this.pestanas.SuspendLayout();
            this.pagOrdenes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).BeginInit();
            this.accionesOT.SuspendLayout();
            this.pagPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.accionesPedido.SuspendLayout();
            this.datosCompra.SuspendLayout();
            this.datosObservacion.SuspendLayout();
            this.accionesDetalle.SuspendLayout();
            this.selector.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.pagBandeja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvisos)).BeginInit();
            this.accionesBandeja.SuspendLayout();
            this.SuspendLayout();
            // 
            // pestanas
            // 
            this.pestanas.Controls.Add(this.pagOrdenes);
            this.pestanas.Controls.Add(this.pagPedido);
            this.pestanas.Controls.Add(this.pagBandeja);
            this.pestanas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pestanas.Location = new System.Drawing.Point(0, 0);
            this.pestanas.Name = "pestanas";
            this.pestanas.SelectedIndex = 0;
            this.pestanas.Size = new System.Drawing.Size(1020, 575);
            this.pestanas.TabIndex = 0;
            // 
            // pagOrdenes
            // 
            this.pagOrdenes.Controls.Add(this.dgvOrdenes);
            this.pagOrdenes.Controls.Add(this.accionesOT);
            this.pagOrdenes.Controls.Add(this.lblOT);
            this.pagOrdenes.Location = new System.Drawing.Point(4, 22);
            this.pagOrdenes.Name = "pagOrdenes";
            this.pagOrdenes.Padding = new System.Windows.Forms.Padding(10);
            this.pagOrdenes.Size = new System.Drawing.Size(1012, 549);
            this.pagOrdenes.TabIndex = 0;
            this.pagOrdenes.Text = "Órdenes de trabajo";
            // 
            // dgvOrdenes
            // 
            this.dgvOrdenes.AllowUserToAddRows = false;
            this.dgvOrdenes.AllowUserToDeleteRows = false;
            this.dgvOrdenes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvOrdenes.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvOrdenes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrdenes.Location = new System.Drawing.Point(10, 40);
            this.dgvOrdenes.MultiSelect = false;
            this.dgvOrdenes.Name = "dgvOrdenes";
            this.dgvOrdenes.ReadOnly = true;
            this.dgvOrdenes.RowHeadersVisible = false;
            this.dgvOrdenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrdenes.Size = new System.Drawing.Size(992, 457);
            this.dgvOrdenes.TabIndex = 0;
            // 
            // accionesOT
            // 
            this.accionesOT.AutoScroll = true;
            this.accionesOT.Controls.Add(this.btnProgramar);
            this.accionesOT.Controls.Add(this.btnSinComponentes);
            this.accionesOT.Controls.Add(this.btnActualizarOT);
            this.accionesOT.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.accionesOT.Location = new System.Drawing.Point(10, 497);
            this.accionesOT.Name = "accionesOT";
            this.accionesOT.Size = new System.Drawing.Size(992, 42);
            this.accionesOT.TabIndex = 1;
            this.accionesOT.WrapContents = false;
            // 
            // btnProgramar
            // 
            this.btnProgramar.AutoSize = true;
            this.btnProgramar.Location = new System.Drawing.Point(3, 3);
            this.btnProgramar.Name = "btnProgramar";
            this.btnProgramar.Size = new System.Drawing.Size(100, 28);
            this.btnProgramar.TabIndex = 0;
            this.btnProgramar.Text = "Programar pedido";
            // 
            // btnSinComponentes
            // 
            this.btnSinComponentes.AutoSize = true;
            this.btnSinComponentes.Location = new System.Drawing.Point(109, 3);
            this.btnSinComponentes.Name = "btnSinComponentes";
            this.btnSinComponentes.Size = new System.Drawing.Size(138, 28);
            this.btnSinComponentes.TabIndex = 1;
            this.btnSinComponentes.Text = "Finalizar sin componentes";
            // 
            // btnActualizarOT
            // 
            this.btnActualizarOT.AutoSize = true;
            this.btnActualizarOT.Location = new System.Drawing.Point(253, 3);
            this.btnActualizarOT.Name = "btnActualizarOT";
            this.btnActualizarOT.Size = new System.Drawing.Size(75, 28);
            this.btnActualizarOT.TabIndex = 2;
            this.btnActualizarOT.Text = "Actualizar";
            // 
            // lblOT
            // 
            this.lblOT.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOT.Location = new System.Drawing.Point(10, 10);
            this.lblOT.Name = "lblOT";
            this.lblOT.Size = new System.Drawing.Size(992, 30);
            this.lblOT.TabIndex = 2;
            this.lblOT.Text = "Órdenes asignadas";
            // 
            // pagPedido
            // 
            this.pagPedido.Controls.Add(this.dgvDetalle);
            this.pagPedido.Controls.Add(this.accionesPedido);
            this.pagPedido.Controls.Add(this.datosCompra);
            this.pagPedido.Controls.Add(this.datosObservacion);
            this.pagPedido.Controls.Add(this.lblDisponibilidad);
            this.pagPedido.Controls.Add(this.accionesDetalle);
            this.pagPedido.Controls.Add(this.lblStock);
            this.pagPedido.Controls.Add(this.selector);
            this.pagPedido.Controls.Add(this.lblEquipo);
            this.pagPedido.Location = new System.Drawing.Point(4, 22);
            this.pagPedido.Name = "pagPedido";
            this.pagPedido.Padding = new System.Windows.Forms.Padding(10);
            this.pagPedido.Size = new System.Drawing.Size(1012, 549);
            this.pagPedido.TabIndex = 1;
            this.pagPedido.Text = "Detalle del pedido";
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvDetalle.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetalle.Location = new System.Drawing.Point(10, 112);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.RowHeadersVisible = false;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(992, 238);
            this.dgvDetalle.TabIndex = 0;
            // 
            // accionesPedido
            // 
            this.accionesPedido.AutoScroll = true;
            this.accionesPedido.Controls.Add(this.btnConfirmar);
            this.accionesPedido.Controls.Add(this.btnCancelar);
            this.accionesPedido.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.accionesPedido.Location = new System.Drawing.Point(10, 350);
            this.accionesPedido.Name = "accionesPedido";
            this.accionesPedido.Size = new System.Drawing.Size(992, 42);
            this.accionesPedido.TabIndex = 1;
            this.accionesPedido.WrapContents = false;
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.AutoSize = true;
            this.btnConfirmar.Location = new System.Drawing.Point(3, 3);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(91, 28);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "Emitir y reservar";
            // 
            // btnCancelar
            // 
            this.btnCancelar.AutoSize = true;
            this.btnCancelar.Location = new System.Drawing.Point(100, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(94, 28);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar pedido";
            // 
            // datosCompra
            // 
            this.datosCompra.AutoScroll = true;
            this.datosCompra.Controls.Add(this.lblMotivo);
            this.datosCompra.Controls.Add(this.txtMotivo);
            this.datosCompra.Controls.Add(this.lblFecha);
            this.datosCompra.Controls.Add(this.dtpFecha);
            this.datosCompra.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.datosCompra.Location = new System.Drawing.Point(10, 392);
            this.datosCompra.Name = "datosCompra";
            this.datosCompra.Size = new System.Drawing.Size(992, 42);
            this.datosCompra.TabIndex = 2;
            this.datosCompra.WrapContents = false;
            // 
            // lblMotivo
            // 
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Location = new System.Drawing.Point(3, 8);
            this.lblMotivo.Margin = new System.Windows.Forms.Padding(3, 8, 5, 3);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(39, 13);
            this.lblMotivo.TabIndex = 0;
            this.lblMotivo.Text = "Motivo";
            // 
            // txtMotivo
            // 
            this.txtMotivo.Location = new System.Drawing.Point(50, 3);
            this.txtMotivo.MaxLength = 200;
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new System.Drawing.Size(245, 20);
            this.txtMotivo.TabIndex = 1;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(301, 8);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(3, 8, 5, 3);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(119, 13);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Nueva fecha propuesta";
            // 
            // dtpFecha
            // 
            this.dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFecha.Location = new System.Drawing.Point(428, 3);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(165, 20);
            this.dtpFecha.TabIndex = 3;
            // 
            // datosObservacion
            // 
            this.datosObservacion.AutoScroll = true;
            this.datosObservacion.Controls.Add(this.lblObservacion);
            this.datosObservacion.Controls.Add(this.txtObservacion);
            this.datosObservacion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.datosObservacion.Location = new System.Drawing.Point(10, 434);
            this.datosObservacion.Name = "datosObservacion";
            this.datosObservacion.Size = new System.Drawing.Size(992, 40);
            this.datosObservacion.TabIndex = 3;
            this.datosObservacion.WrapContents = false;
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Location = new System.Drawing.Point(3, 8);
            this.lblObservacion.Margin = new System.Windows.Forms.Padding(3, 8, 5, 3);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(78, 13);
            this.lblObservacion.TabIndex = 0;
            this.lblObservacion.Text = "Observaciones";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(89, 3);
            this.txtObservacion.MaxLength = 250;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(450, 20);
            this.txtObservacion.TabIndex = 1;
            // 
            // lblDisponibilidad
            // 
            this.lblDisponibilidad.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDisponibilidad.Location = new System.Drawing.Point(10, 474);
            this.lblDisponibilidad.Name = "lblDisponibilidad";
            this.lblDisponibilidad.Size = new System.Drawing.Size(992, 25);
            this.lblDisponibilidad.TabIndex = 4;
            // 
            // accionesDetalle
            // 
            this.accionesDetalle.AutoScroll = true;
            this.accionesDetalle.Controls.Add(this.btnQuitar);
            this.accionesDetalle.Controls.Add(this.btnStock);
            this.accionesDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.accionesDetalle.Location = new System.Drawing.Point(10, 499);
            this.accionesDetalle.Name = "accionesDetalle";
            this.accionesDetalle.Size = new System.Drawing.Size(992, 40);
            this.accionesDetalle.TabIndex = 5;
            this.accionesDetalle.WrapContents = false;
            // 
            // btnQuitar
            // 
            this.btnQuitar.AutoSize = true;
            this.btnQuitar.Location = new System.Drawing.Point(3, 3);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(111, 28);
            this.btnQuitar.TabIndex = 0;
            this.btnQuitar.Text = "Quitar seleccionado";
            // 
            // btnStock
            // 
            this.btnStock.AutoSize = true;
            this.btnStock.Location = new System.Drawing.Point(120, 3);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(129, 28);
            this.btnStock.TabIndex = 1;
            this.btnStock.Text = "Actualizar disponibilidad";
            // 
            // lblStock
            // 
            this.lblStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStock.Location = new System.Drawing.Point(10, 82);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(992, 30);
            this.lblStock.TabIndex = 6;
            // 
            // selector
            // 
            this.selector.AutoScroll = true;
            this.selector.Controls.Add(this.lblComponente);
            this.selector.Controls.Add(this.cboComponente);
            this.selector.Controls.Add(this.lblCantidad);
            this.selector.Controls.Add(this.nudCantidad);
            this.selector.Controls.Add(this.btnAgregar);
            this.selector.Dock = System.Windows.Forms.DockStyle.Top;
            this.selector.Location = new System.Drawing.Point(10, 40);
            this.selector.Name = "selector";
            this.selector.Size = new System.Drawing.Size(992, 42);
            this.selector.TabIndex = 7;
            this.selector.WrapContents = false;
            // 
            // lblComponente
            // 
            this.lblComponente.AutoSize = true;
            this.lblComponente.Location = new System.Drawing.Point(3, 8);
            this.lblComponente.Margin = new System.Windows.Forms.Padding(3, 8, 5, 3);
            this.lblComponente.Name = "lblComponente";
            this.lblComponente.Size = new System.Drawing.Size(67, 13);
            this.lblComponente.TabIndex = 0;
            this.lblComponente.Text = "Componente";
            // 
            // cboComponente
            // 
            this.cboComponente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboComponente.Location = new System.Drawing.Point(78, 3);
            this.cboComponente.Name = "cboComponente";
            this.cboComponente.Size = new System.Drawing.Size(295, 21);
            this.cboComponente.TabIndex = 1;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(379, 8);
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(3, 8, 5, 3);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(49, 13);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(436, 3);
            this.nudCantidad.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(90, 20);
            this.nudCantidad.TabIndex = 3;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAgregar
            // 
            this.btnAgregar.AutoSize = true;
            this.btnAgregar.Location = new System.Drawing.Point(532, 3);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(146, 28);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.Text = "Agregar / cambiar cantidad";
            // 
            // lblEquipo
            // 
            this.lblEquipo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEquipo.Location = new System.Drawing.Point(10, 10);
            this.lblEquipo.Name = "lblEquipo";
            this.lblEquipo.Size = new System.Drawing.Size(992, 30);
            this.lblEquipo.TabIndex = 8;
            // 
            // pagBandeja
            // 
            this.pagBandeja.Controls.Add(this.dgvAvisos);
            this.pagBandeja.Controls.Add(this.accionesBandeja);
            this.pagBandeja.Controls.Add(this.lblBandeja);
            this.pagBandeja.Location = new System.Drawing.Point(4, 22);
            this.pagBandeja.Name = "pagBandeja";
            this.pagBandeja.Padding = new System.Windows.Forms.Padding(10);
            this.pagBandeja.Size = new System.Drawing.Size(1012, 549);
            this.pagBandeja.TabIndex = 2;
            this.pagBandeja.Text = "Jefe de Mantenimiento";
            // 
            // dgvAvisos
            // 
            this.dgvAvisos.AllowUserToAddRows = false;
            this.dgvAvisos.AllowUserToDeleteRows = false;
            this.dgvAvisos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvAvisos.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAvisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvisos.Location = new System.Drawing.Point(10, 40);
            this.dgvAvisos.MultiSelect = false;
            this.dgvAvisos.Name = "dgvAvisos";
            this.dgvAvisos.ReadOnly = true;
            this.dgvAvisos.RowHeadersVisible = false;
            this.dgvAvisos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvisos.Size = new System.Drawing.Size(992, 457);
            this.dgvAvisos.TabIndex = 0;
            // 
            // accionesBandeja
            // 
            this.accionesBandeja.AutoScroll = true;
            this.accionesBandeja.Controls.Add(this.btnActualizarBandeja);
            this.accionesBandeja.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.accionesBandeja.Location = new System.Drawing.Point(10, 497);
            this.accionesBandeja.Name = "accionesBandeja";
            this.accionesBandeja.Size = new System.Drawing.Size(992, 42);
            this.accionesBandeja.TabIndex = 1;
            this.accionesBandeja.WrapContents = false;
            // 
            // btnActualizarBandeja
            // 
            this.btnActualizarBandeja.AutoSize = true;
            this.btnActualizarBandeja.Location = new System.Drawing.Point(3, 3);
            this.btnActualizarBandeja.Name = "btnActualizarBandeja";
            this.btnActualizarBandeja.Size = new System.Drawing.Size(104, 28);
            this.btnActualizarBandeja.TabIndex = 0;
            this.btnActualizarBandeja.Text = "Actualizar bandeja";
            // 
            // lblBandeja
            // 
            this.lblBandeja.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBandeja.Location = new System.Drawing.Point(10, 10);
            this.lblBandeja.Name = "lblBandeja";
            this.lblBandeja.Size = new System.Drawing.Size(992, 30);
            this.lblBandeja.TabIndex = 2;
            this.lblBandeja.Text = "Reprogramaciones pendientes";
            // 
            // frmEmitirOrdenPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 575);
            this.Controls.Add(this.pestanas);
            this.MinimumSize = new System.Drawing.Size(850, 490);
            this.Name = "frmEmitirOrdenPedido";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Programación de órdenes de pedido";
            this.pestanas.ResumeLayout(false);
            this.pagOrdenes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).EndInit();
            this.accionesOT.ResumeLayout(false);
            this.accionesOT.PerformLayout();
            this.pagPedido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.accionesPedido.ResumeLayout(false);
            this.accionesPedido.PerformLayout();
            this.datosCompra.ResumeLayout(false);
            this.datosCompra.PerformLayout();
            this.datosObservacion.ResumeLayout(false);
            this.datosObservacion.PerformLayout();
            this.accionesDetalle.ResumeLayout(false);
            this.accionesDetalle.PerformLayout();
            this.selector.ResumeLayout(false);
            this.selector.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.pagBandeja.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvisos)).EndInit();
            this.accionesBandeja.ResumeLayout(false);
            this.accionesBandeja.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
