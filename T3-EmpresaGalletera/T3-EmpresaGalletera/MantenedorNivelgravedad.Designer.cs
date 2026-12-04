namespace Detección_Automática_de_Incidencias
{
    partial class MantenedorNivelgravedad
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvNivelgravedad = new System.Windows.Forms.DataGridView();
            this.grupBoxDatos = new System.Windows.Forms.GroupBox();
            this.cbkEstadoNivelgravedad = new System.Windows.Forms.CheckBox();
            this.txtexcesoDesde = new System.Windows.Forms.TextBox();
            this.txtexcesoHasta = new System.Windows.Forms.TextBox();
            this.txtcodigo = new System.Windows.Forms.TextBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtNivelgravedadID = new System.Windows.Forms.TextBox();
            this.lblexcesoHasta = new System.Windows.Forms.Label();
            this.lblexcesoDesde = new System.Windows.Forms.Label();
            this.lblnombre = new System.Windows.Forms.Label();
            this.lblcodigo = new System.Windows.Forms.Label();
            this.lblNivelgravedadID = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnDeshabilitar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNivelgravedad)).BeginInit();
            this.grupBoxDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvNivelgravedad
            // 
            this.dgvNivelgravedad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNivelgravedad.Location = new System.Drawing.Point(12, 12);
            this.dgvNivelgravedad.Name = "dgvNivelgravedad";
            this.dgvNivelgravedad.Size = new System.Drawing.Size(413, 186);
            this.dgvNivelgravedad.TabIndex = 1;
            this.dgvNivelgravedad.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNivelgravedad_CellContentClick);
            // 
            // grupBoxDatos
            // 
            this.grupBoxDatos.Controls.Add(this.cbkEstadoNivelgravedad);
            this.grupBoxDatos.Controls.Add(this.txtexcesoDesde);
            this.grupBoxDatos.Controls.Add(this.txtexcesoHasta);
            this.grupBoxDatos.Controls.Add(this.txtcodigo);
            this.grupBoxDatos.Controls.Add(this.txtnombre);
            this.grupBoxDatos.Controls.Add(this.txtNivelgravedadID);
            this.grupBoxDatos.Controls.Add(this.lblexcesoHasta);
            this.grupBoxDatos.Controls.Add(this.lblexcesoDesde);
            this.grupBoxDatos.Controls.Add(this.lblnombre);
            this.grupBoxDatos.Controls.Add(this.lblcodigo);
            this.grupBoxDatos.Controls.Add(this.lblNivelgravedadID);
            this.grupBoxDatos.Location = new System.Drawing.Point(12, 224);
            this.grupBoxDatos.Name = "grupBoxDatos";
            this.grupBoxDatos.Size = new System.Drawing.Size(411, 174);
            this.grupBoxDatos.TabIndex = 2;
            this.grupBoxDatos.TabStop = false;
            this.grupBoxDatos.Text = "Datos de Niveles de Gravedad";
            // 
            // cbkEstadoNivelgravedad
            // 
            this.cbkEstadoNivelgravedad.AutoSize = true;
            this.cbkEstadoNivelgravedad.Checked = true;
            this.cbkEstadoNivelgravedad.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbkEstadoNivelgravedad.Location = new System.Drawing.Point(346, 91);
            this.cbkEstadoNivelgravedad.Name = "cbkEstadoNivelgravedad";
            this.cbkEstadoNivelgravedad.Size = new System.Drawing.Size(59, 17);
            this.cbkEstadoNivelgravedad.TabIndex = 10;
            this.cbkEstadoNivelgravedad.Text = "Estado";
            this.cbkEstadoNivelgravedad.UseVisualStyleBackColor = true;
            // 
            // txtexcesoDesde
            // 
            this.txtexcesoDesde.Location = new System.Drawing.Point(111, 120);
            this.txtexcesoDesde.Name = "txtexcesoDesde";
            this.txtexcesoDesde.Size = new System.Drawing.Size(152, 20);
            this.txtexcesoDesde.TabIndex = 9;
            // 
            // txtexcesoHasta
            // 
            this.txtexcesoHasta.Location = new System.Drawing.Point(111, 146);
            this.txtexcesoHasta.Name = "txtexcesoHasta";
            this.txtexcesoHasta.Size = new System.Drawing.Size(152, 20);
            this.txtexcesoHasta.TabIndex = 8;
            // 
            // txtcodigo
            // 
            this.txtcodigo.Location = new System.Drawing.Point(111, 59);
            this.txtcodigo.Name = "txtcodigo";
            this.txtcodigo.Size = new System.Drawing.Size(152, 20);
            this.txtcodigo.TabIndex = 7;
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(111, 88);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(211, 20);
            this.txtnombre.TabIndex = 6;
            // 
            // txtNivelgravedadID
            // 
            this.txtNivelgravedadID.Location = new System.Drawing.Point(111, 33);
            this.txtNivelgravedadID.Name = "txtNivelgravedadID";
            this.txtNivelgravedadID.Size = new System.Drawing.Size(70, 20);
            this.txtNivelgravedadID.TabIndex = 5;
            // 
            // lblexcesoHasta
            // 
            this.lblexcesoHasta.AutoSize = true;
            this.lblexcesoHasta.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblexcesoHasta.Location = new System.Drawing.Point(24, 153);
            this.lblexcesoHasta.Name = "lblexcesoHasta";
            this.lblexcesoHasta.Size = new System.Drawing.Size(76, 13);
            this.lblexcesoHasta.TabIndex = 4;
            this.lblexcesoHasta.Text = "Exceso hasta:";
            // 
            // lblexcesoDesde
            // 
            this.lblexcesoDesde.AutoSize = true;
            this.lblexcesoDesde.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblexcesoDesde.Location = new System.Drawing.Point(24, 123);
            this.lblexcesoDesde.Name = "lblexcesoDesde";
            this.lblexcesoDesde.Size = new System.Drawing.Size(79, 13);
            this.lblexcesoDesde.TabIndex = 3;
            this.lblexcesoDesde.Text = "Exceso desde:";
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnombre.Location = new System.Drawing.Point(24, 92);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(53, 13);
            this.lblnombre.TabIndex = 2;
            this.lblnombre.Text = "Nombre:";
            // 
            // lblcodigo
            // 
            this.lblcodigo.AutoSize = true;
            this.lblcodigo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcodigo.Location = new System.Drawing.Point(24, 62);
            this.lblcodigo.Name = "lblcodigo";
            this.lblcodigo.Size = new System.Drawing.Size(48, 13);
            this.lblcodigo.TabIndex = 1;
            this.lblcodigo.Text = "Código:";
            // 
            // lblNivelgravedadID
            // 
            this.lblNivelgravedadID.AutoSize = true;
            this.lblNivelgravedadID.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivelgravedadID.Location = new System.Drawing.Point(24, 30);
            this.lblNivelgravedadID.Name = "lblNivelgravedadID";
            this.lblNivelgravedadID.Size = new System.Drawing.Size(50, 13);
            this.lblNivelgravedadID.TabIndex = 0;
            this.lblNivelgravedadID.Text = "Id Nivel:";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(466, 352);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(466, 301);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 23);
            this.btnModificar.TabIndex = 14;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(466, 254);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 13;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(466, 175);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 12;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnDeshabilitar
            // 
            this.btnDeshabilitar.Location = new System.Drawing.Point(466, 118);
            this.btnDeshabilitar.Name = "btnDeshabilitar";
            this.btnDeshabilitar.Size = new System.Drawing.Size(75, 23);
            this.btnDeshabilitar.TabIndex = 11;
            this.btnDeshabilitar.Text = "Deshabilitar";
            this.btnDeshabilitar.UseVisualStyleBackColor = true;
            this.btnDeshabilitar.Click += new System.EventHandler(this.btnDeshabilitar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(466, 68);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(75, 23);
            this.btnEditar.TabIndex = 10;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(466, 12);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnNuevo.TabIndex = 9;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // MantenedorNivelgravedad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(578, 410);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnDeshabilitar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grupBoxDatos);
            this.Controls.Add(this.dgvNivelgravedad);
            this.Name = "MantenedorNivelgravedad";
            this.Text = "MantenedorNivelgravedad";
            ((System.ComponentModel.ISupportInitialize)(this.dgvNivelgravedad)).EndInit();
            this.grupBoxDatos.ResumeLayout(false);
            this.grupBoxDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvNivelgravedad;
        private System.Windows.Forms.GroupBox grupBoxDatos;
        private System.Windows.Forms.CheckBox cbkEstadoNivelgravedad;
        private System.Windows.Forms.TextBox txtexcesoDesde;
        private System.Windows.Forms.TextBox txtexcesoHasta;
        private System.Windows.Forms.TextBox txtcodigo;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtNivelgravedadID;
        private System.Windows.Forms.Label lblexcesoHasta;
        private System.Windows.Forms.Label lblexcesoDesde;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.Label lblcodigo;
        private System.Windows.Forms.Label lblNivelgravedadID;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnDeshabilitar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnNuevo;
    }
}