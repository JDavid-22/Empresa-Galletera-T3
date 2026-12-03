namespace Detección_Automática_de_Incidencias
{
    partial class MantenedorComponente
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
            this.dgvComponente = new System.Windows.Forms.DataGridView();
            this.grupBoxDatos = new System.Windows.Forms.GroupBox();
            this.cbkEstadoComponente = new System.Windows.Forms.CheckBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtcodigo = new System.Windows.Forms.TextBox();
            this.txtComponenteID = new System.Windows.Forms.TextBox();
            this.lbltipo = new System.Windows.Forms.Label();
            this.lblnombre = new System.Windows.Forms.Label();
            this.lblcodigo = new System.Windows.Forms.Label();
            this.lblComponenteID = new System.Windows.Forms.Label();
            this.cboEquipoID = new System.Windows.Forms.ComboBox();
            this.txttipo = new System.Windows.Forms.TextBox();
            this.lblEquipoID = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnDeshabilitar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponente)).BeginInit();
            this.grupBoxDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvComponente
            // 
            this.dgvComponente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComponente.Location = new System.Drawing.Point(12, 12);
            this.dgvComponente.Name = "dgvComponente";
            this.dgvComponente.Size = new System.Drawing.Size(413, 186);
            this.dgvComponente.TabIndex = 1;
            this.dgvComponente.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvComponente_CellContentClick);
            // 
            // grupBoxDatos
            // 
            this.grupBoxDatos.Controls.Add(this.cboEquipoID);
            this.grupBoxDatos.Controls.Add(this.cbkEstadoComponente);
            this.grupBoxDatos.Controls.Add(this.txtnombre);
            this.grupBoxDatos.Controls.Add(this.txttipo);
            this.grupBoxDatos.Controls.Add(this.txtcodigo);
            this.grupBoxDatos.Controls.Add(this.txtComponenteID);
            this.grupBoxDatos.Controls.Add(this.lblEquipoID);
            this.grupBoxDatos.Controls.Add(this.lbltipo);
            this.grupBoxDatos.Controls.Add(this.lblnombre);
            this.grupBoxDatos.Controls.Add(this.lblcodigo);
            this.grupBoxDatos.Controls.Add(this.lblComponenteID);
            this.grupBoxDatos.Location = new System.Drawing.Point(12, 224);
            this.grupBoxDatos.Name = "grupBoxDatos";
            this.grupBoxDatos.Size = new System.Drawing.Size(411, 174);
            this.grupBoxDatos.TabIndex = 2;
            this.grupBoxDatos.TabStop = false;
            this.grupBoxDatos.Text = "Datos de Componentes";
            // 
            // cbkEstadoComponente
            // 
            this.cbkEstadoComponente.AutoSize = true;
            this.cbkEstadoComponente.Checked = true;
            this.cbkEstadoComponente.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbkEstadoComponente.Location = new System.Drawing.Point(332, 90);
            this.cbkEstadoComponente.Name = "cbkEstadoComponente";
            this.cbkEstadoComponente.Size = new System.Drawing.Size(59, 17);
            this.cbkEstadoComponente.TabIndex = 10;
            this.cbkEstadoComponente.Text = "Estado";
            this.cbkEstadoComponente.UseVisualStyleBackColor = true;
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(114, 120);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(152, 20);
            this.txtnombre.TabIndex = 9;
            // 
            // txtcodigo
            // 
            this.txtcodigo.Location = new System.Drawing.Point(114, 55);
            this.txtcodigo.Name = "txtcodigo";
            this.txtcodigo.Size = new System.Drawing.Size(152, 20);
            this.txtcodigo.TabIndex = 7;
            // 
            // txtComponenteID
            // 
            this.txtComponenteID.Location = new System.Drawing.Point(114, 30);
            this.txtComponenteID.Name = "txtComponenteID";
            this.txtComponenteID.Size = new System.Drawing.Size(70, 20);
            this.txtComponenteID.TabIndex = 5;
            // 
            // lbltipo
            // 
            this.lbltipo.AutoSize = true;
            this.lbltipo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltipo.Location = new System.Drawing.Point(17, 153);
            this.lbltipo.Name = "lbltipo";
            this.lbltipo.Size = new System.Drawing.Size(33, 13);
            this.lbltipo.TabIndex = 3;
            this.lbltipo.Text = "Tipo:";
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnombre.Location = new System.Drawing.Point(17, 127);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(53, 13);
            this.lblnombre.TabIndex = 2;
            this.lblnombre.Text = "Nombre:";
            // 
            // lblcodigo
            // 
            this.lblcodigo.AutoSize = true;
            this.lblcodigo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcodigo.Location = new System.Drawing.Point(17, 62);
            this.lblcodigo.Name = "lblcodigo";
            this.lblcodigo.Size = new System.Drawing.Size(48, 13);
            this.lblcodigo.TabIndex = 1;
            this.lblcodigo.Text = "Código:";
            // 
            // lblComponenteID
            // 
            this.lblComponenteID.AutoSize = true;
            this.lblComponenteID.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComponenteID.Location = new System.Drawing.Point(17, 30);
            this.lblComponenteID.Name = "lblComponenteID";
            this.lblComponenteID.Size = new System.Drawing.Size(91, 13);
            this.lblComponenteID.TabIndex = 0;
            this.lblComponenteID.Text = "Id Componente:";
            // 
            // cboEquipoID
            // 
            this.cboEquipoID.FormattingEnabled = true;
            this.cboEquipoID.Location = new System.Drawing.Point(114, 88);
            this.cboEquipoID.Name = "cboEquipoID";
            this.cboEquipoID.Size = new System.Drawing.Size(152, 21);
            this.cboEquipoID.TabIndex = 11;
            // 
            // txttipo
            // 
            this.txttipo.Location = new System.Drawing.Point(114, 146);
            this.txttipo.Name = "txttipo";
            this.txttipo.Size = new System.Drawing.Size(152, 20);
            this.txttipo.TabIndex = 8;
            // 
            // lblEquipoID
            // 
            this.lblEquipoID.AutoSize = true;
            this.lblEquipoID.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipoID.Location = new System.Drawing.Point(17, 95);
            this.lblEquipoID.Name = "lblEquipoID";
            this.lblEquipoID.Size = new System.Drawing.Size(55, 13);
            this.lblEquipoID.TabIndex = 4;
            this.lblEquipoID.Text = "Equipo: *";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(469, 352);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(469, 301);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 23);
            this.btnModificar.TabIndex = 14;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(469, 254);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 13;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(469, 175);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 12;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnDeshabilitar
            // 
            this.btnDeshabilitar.Location = new System.Drawing.Point(469, 118);
            this.btnDeshabilitar.Name = "btnDeshabilitar";
            this.btnDeshabilitar.Size = new System.Drawing.Size(75, 23);
            this.btnDeshabilitar.TabIndex = 11;
            this.btnDeshabilitar.Text = "Deshabilitar";
            this.btnDeshabilitar.UseVisualStyleBackColor = true;
            this.btnDeshabilitar.Click += new System.EventHandler(this.btnDeshabilitar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(469, 68);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(75, 23);
            this.btnEditar.TabIndex = 10;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(469, 12);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnNuevo.TabIndex = 9;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // MantenedorComponente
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
            this.Controls.Add(this.dgvComponente);
            this.Name = "MantenedorComponente";
            this.Text = "MantenedorComponente";
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponente)).EndInit();
            this.grupBoxDatos.ResumeLayout(false);
            this.grupBoxDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvComponente;
        private System.Windows.Forms.GroupBox grupBoxDatos;
        private System.Windows.Forms.CheckBox cbkEstadoComponente;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtcodigo;
        private System.Windows.Forms.TextBox txtComponenteID;
        private System.Windows.Forms.Label lbltipo;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.Label lblcodigo;
        private System.Windows.Forms.Label lblComponenteID;
        private System.Windows.Forms.ComboBox cboEquipoID;
        private System.Windows.Forms.TextBox txttipo;
        private System.Windows.Forms.Label lblEquipoID;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnDeshabilitar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnNuevo;
    }
}