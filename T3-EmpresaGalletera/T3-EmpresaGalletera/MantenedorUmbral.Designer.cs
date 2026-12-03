namespace Detección_Automática_de_Incidencias
{
    partial class MantenedorUmbral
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
            this.dgvUmbral = new System.Windows.Forms.DataGridView();
            this.grupBoxDatos = new System.Windows.Forms.GroupBox();
            this.cboEquipoID = new System.Windows.Forms.ComboBox();
            this.cbkEstadoUmbral = new System.Windows.Forms.CheckBox();
            this.txtvalorMaximo = new System.Windows.Forms.TextBox();
            this.txtvalorMinimo = new System.Windows.Forms.TextBox();
            this.txtUmbralID = new System.Windows.Forms.TextBox();
            this.lblvalorMaximo = new System.Windows.Forms.Label();
            this.lblvalorMinimo = new System.Windows.Forms.Label();
            this.lblEquipoID = new System.Windows.Forms.Label();
            this.lblUmbralID = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnDeshabilitar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnModificarr = new System.Windows.Forms.Button();
            this.btnCancelarr = new System.Windows.Forms.Button();
            this.btnAgregarr = new System.Windows.Forms.Button();
            this.btnSalirr = new System.Windows.Forms.Button();
            this.btnDesha = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnNuev = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUmbral)).BeginInit();
            this.grupBoxDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUmbral
            // 
            this.dgvUmbral.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUmbral.Location = new System.Drawing.Point(12, 12);
            this.dgvUmbral.Name = "dgvUmbral";
            this.dgvUmbral.Size = new System.Drawing.Size(413, 186);
            this.dgvUmbral.TabIndex = 1;
            this.dgvUmbral.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUmbral_CellContentClick);
            // 
            // grupBoxDatos
            // 
            this.grupBoxDatos.Controls.Add(this.cboEquipoID);
            this.grupBoxDatos.Controls.Add(this.cbkEstadoUmbral);
            this.grupBoxDatos.Controls.Add(this.txtvalorMaximo);
            this.grupBoxDatos.Controls.Add(this.txtvalorMinimo);
            this.grupBoxDatos.Controls.Add(this.txtUmbralID);
            this.grupBoxDatos.Controls.Add(this.lblvalorMaximo);
            this.grupBoxDatos.Controls.Add(this.lblvalorMinimo);
            this.grupBoxDatos.Controls.Add(this.lblEquipoID);
            this.grupBoxDatos.Controls.Add(this.lblUmbralID);
            this.grupBoxDatos.Location = new System.Drawing.Point(14, 224);
            this.grupBoxDatos.Name = "grupBoxDatos";
            this.grupBoxDatos.Size = new System.Drawing.Size(411, 174);
            this.grupBoxDatos.TabIndex = 2;
            this.grupBoxDatos.TabStop = false;
            this.grupBoxDatos.Text = "Datos de Umbrales de Tolerancia";
            // 
            // cboEquipoID
            // 
            this.cboEquipoID.FormattingEnabled = true;
            this.cboEquipoID.Location = new System.Drawing.Point(102, 62);
            this.cboEquipoID.Name = "cboEquipoID";
            this.cboEquipoID.Size = new System.Drawing.Size(149, 21);
            this.cboEquipoID.TabIndex = 11;
            // 
            // cbkEstadoUmbral
            // 
            this.cbkEstadoUmbral.AutoSize = true;
            this.cbkEstadoUmbral.Checked = true;
            this.cbkEstadoUmbral.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbkEstadoUmbral.Location = new System.Drawing.Point(346, 88);
            this.cbkEstadoUmbral.Name = "cbkEstadoUmbral";
            this.cbkEstadoUmbral.Size = new System.Drawing.Size(59, 17);
            this.cbkEstadoUmbral.TabIndex = 10;
            this.cbkEstadoUmbral.Text = "Estado";
            this.cbkEstadoUmbral.UseVisualStyleBackColor = true;
            // 
            // txtvalorMaximo
            // 
            this.txtvalorMaximo.Location = new System.Drawing.Point(102, 138);
            this.txtvalorMaximo.Name = "txtvalorMaximo";
            this.txtvalorMaximo.Size = new System.Drawing.Size(152, 20);
            this.txtvalorMaximo.TabIndex = 9;
            // 
            // txtvalorMinimo
            // 
            this.txtvalorMinimo.Location = new System.Drawing.Point(102, 99);
            this.txtvalorMinimo.Name = "txtvalorMinimo";
            this.txtvalorMinimo.Size = new System.Drawing.Size(211, 20);
            this.txtvalorMinimo.TabIndex = 6;
            // 
            // txtUmbralID
            // 
            this.txtUmbralID.Location = new System.Drawing.Point(102, 27);
            this.txtUmbralID.Name = "txtUmbralID";
            this.txtUmbralID.Size = new System.Drawing.Size(70, 20);
            this.txtUmbralID.TabIndex = 5;
            // 
            // lblvalorMaximo
            // 
            this.lblvalorMaximo.AutoSize = true;
            this.lblvalorMaximo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvalorMaximo.Location = new System.Drawing.Point(15, 138);
            this.lblvalorMaximo.Name = "lblvalorMaximo";
            this.lblvalorMaximo.Size = new System.Drawing.Size(81, 13);
            this.lblvalorMaximo.TabIndex = 3;
            this.lblvalorMaximo.Text = "Valor máximo:";
            // 
            // lblvalorMinimo
            // 
            this.lblvalorMinimo.AutoSize = true;
            this.lblvalorMinimo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvalorMinimo.Location = new System.Drawing.Point(15, 99);
            this.lblvalorMinimo.Name = "lblvalorMinimo";
            this.lblvalorMinimo.Size = new System.Drawing.Size(79, 13);
            this.lblvalorMinimo.TabIndex = 2;
            this.lblvalorMinimo.Text = "Valor mínimo:";
            // 
            // lblEquipoID
            // 
            this.lblEquipoID.AutoSize = true;
            this.lblEquipoID.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipoID.Location = new System.Drawing.Point(17, 62);
            this.lblEquipoID.Name = "lblEquipoID";
            this.lblEquipoID.Size = new System.Drawing.Size(55, 13);
            this.lblEquipoID.TabIndex = 1;
            this.lblEquipoID.Text = "Equipo: *";
            // 
            // lblUmbralID
            // 
            this.lblUmbralID.AutoSize = true;
            this.lblUmbralID.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUmbralID.Location = new System.Drawing.Point(17, 30);
            this.lblUmbralID.Name = "lblUmbralID";
            this.lblUmbralID.Size = new System.Drawing.Size(61, 13);
            this.lblUmbralID.TabIndex = 0;
            this.lblUmbralID.Text = "Id Umbral:";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(463, 12);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(463, 12);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 23);
            this.btnModificar.TabIndex = 14;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(463, 12);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 13;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(463, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 12;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnDeshabilitar
            // 
            this.btnDeshabilitar.Location = new System.Drawing.Point(463, 12);
            this.btnDeshabilitar.Name = "btnDeshabilitar";
            this.btnDeshabilitar.Size = new System.Drawing.Size(75, 23);
            this.btnDeshabilitar.TabIndex = 11;
            this.btnDeshabilitar.Text = "Deshabilitar";
            this.btnDeshabilitar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(463, 12);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(75, 23);
            this.btnEditar.TabIndex = 10;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(463, 12);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnNuevo.TabIndex = 9;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnModificarr
            // 
            this.btnModificarr.Location = new System.Drawing.Point(466, 299);
            this.btnModificarr.Name = "btnModificarr";
            this.btnModificarr.Size = new System.Drawing.Size(75, 23);
            this.btnModificarr.TabIndex = 17;
            this.btnModificarr.Text = "Modificar";
            this.btnModificarr.UseVisualStyleBackColor = true;
            this.btnModificarr.Click += new System.EventHandler(this.btnModificarr_Click);
            // 
            // btnCancelarr
            // 
            this.btnCancelarr.Location = new System.Drawing.Point(466, 349);
            this.btnCancelarr.Name = "btnCancelarr";
            this.btnCancelarr.Size = new System.Drawing.Size(75, 23);
            this.btnCancelarr.TabIndex = 16;
            this.btnCancelarr.Text = "Cancelar";
            this.btnCancelarr.UseVisualStyleBackColor = true;
            this.btnCancelarr.Click += new System.EventHandler(this.btnCancelarr_Click);
            // 
            // btnAgregarr
            // 
            this.btnAgregarr.Location = new System.Drawing.Point(466, 246);
            this.btnAgregarr.Name = "btnAgregarr";
            this.btnAgregarr.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarr.TabIndex = 15;
            this.btnAgregarr.Text = "Agregar";
            this.btnAgregarr.UseVisualStyleBackColor = true;
            this.btnAgregarr.Click += new System.EventHandler(this.btnAgregarr_Click);
            // 
            // btnSalirr
            // 
            this.btnSalirr.Location = new System.Drawing.Point(466, 175);
            this.btnSalirr.Name = "btnSalirr";
            this.btnSalirr.Size = new System.Drawing.Size(75, 23);
            this.btnSalirr.TabIndex = 14;
            this.btnSalirr.Text = "Salir";
            this.btnSalirr.UseVisualStyleBackColor = true;
            this.btnSalirr.Click += new System.EventHandler(this.btnSalirr_Click);
            // 
            // btnDesha
            // 
            this.btnDesha.Location = new System.Drawing.Point(466, 119);
            this.btnDesha.Name = "btnDesha";
            this.btnDesha.Size = new System.Drawing.Size(75, 23);
            this.btnDesha.TabIndex = 13;
            this.btnDesha.Text = "Deshabilitar";
            this.btnDesha.UseVisualStyleBackColor = true;
            this.btnDesha.Click += new System.EventHandler(this.btnDesha_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(466, 65);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 12;
            this.btnEdit.Text = "Editar";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnNuev
            // 
            this.btnNuev.Location = new System.Drawing.Point(466, 12);
            this.btnNuev.Name = "btnNuev";
            this.btnNuev.Size = new System.Drawing.Size(75, 23);
            this.btnNuev.TabIndex = 11;
            this.btnNuev.Text = "Nuevo";
            this.btnNuev.UseVisualStyleBackColor = true;
            this.btnNuev.Click += new System.EventHandler(this.btnNuev_Click);
            // 
            // MantenedorUmbral
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(578, 410);
            this.Controls.Add(this.btnModificarr);
            this.Controls.Add(this.btnCancelarr);
            this.Controls.Add(this.btnAgregarr);
            this.Controls.Add(this.btnSalirr);
            this.Controls.Add(this.btnDesha);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnNuev);
            this.Controls.Add(this.grupBoxDatos);
            this.Controls.Add(this.dgvUmbral);
            this.Name = "MantenedorUmbral";
            this.Text = "MantenedorUmbral";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUmbral)).EndInit();
            this.grupBoxDatos.ResumeLayout(false);
            this.grupBoxDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvUmbral;
        private System.Windows.Forms.GroupBox grupBoxDatos;
        private System.Windows.Forms.CheckBox cbkEstadoUmbral;
        private System.Windows.Forms.TextBox txtvalorMaximo;
        private System.Windows.Forms.TextBox txtvalorMinimo;
        private System.Windows.Forms.TextBox txtUmbralID;
        private System.Windows.Forms.Label lblvalorMaximo;
        private System.Windows.Forms.Label lblvalorMinimo;
        private System.Windows.Forms.Label lblEquipoID;
        private System.Windows.Forms.Label lblUmbralID;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnDeshabilitar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.ComboBox cboEquipoID;
        private System.Windows.Forms.Button btnModificarr;
        private System.Windows.Forms.Button btnCancelarr;
        private System.Windows.Forms.Button btnAgregarr;
        private System.Windows.Forms.Button btnSalirr;
        private System.Windows.Forms.Button btnDesha;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnNuev;
    }
}