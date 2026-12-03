namespace Detección_Automática_de_Incidencias
{
    partial class RegistrarIncidencias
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
            this.lblEquipo = new System.Windows.Forms.Label();
            this.lblComponente = new System.Windows.Forms.Label();
            this.lblTipoincidencia = new System.Windows.Forms.Label();
            this.lblValorObservado = new System.Windows.Forms.Label();
            this.lblNivelGravedad = new System.Windows.Forms.Label();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.cboEquipo = new System.Windows.Forms.ComboBox();
            this.cboComponente = new System.Windows.Forms.ComboBox();
            this.cboTipoincidencia = new System.Windows.Forms.ComboBox();
            this.txtValorObservado = new System.Windows.Forms.TextBox();
            this.btnGrabar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.txtNivelGravedad = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblEquipo
            // 
            this.lblEquipo.AutoSize = true;
            this.lblEquipo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipo.Location = new System.Drawing.Point(25, 25);
            this.lblEquipo.Name = "lblEquipo";
            this.lblEquipo.Size = new System.Drawing.Size(65, 17);
            this.lblEquipo.TabIndex = 0;
            this.lblEquipo.Text = "Equipo: *";
            // 
            // lblComponente
            // 
            this.lblComponente.AutoSize = true;
            this.lblComponente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComponente.Location = new System.Drawing.Point(25, 67);
            this.lblComponente.Name = "lblComponente";
            this.lblComponente.Size = new System.Drawing.Size(158, 17);
            this.lblComponente.TabIndex = 1;
            this.lblComponente.Text = "Componente afectado: *";
            // 
            // lblTipoincidencia
            // 
            this.lblTipoincidencia.AutoSize = true;
            this.lblTipoincidencia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoincidencia.Location = new System.Drawing.Point(25, 107);
            this.lblTipoincidencia.Name = "lblTipoincidencia";
            this.lblTipoincidencia.Size = new System.Drawing.Size(135, 17);
            this.lblTipoincidencia.TabIndex = 2;
            this.lblTipoincidencia.Text = "Tipo de incidencia: *";
            // 
            // lblValorObservado
            // 
            this.lblValorObservado.AutoSize = true;
            this.lblValorObservado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorObservado.Location = new System.Drawing.Point(25, 142);
            this.lblValorObservado.Name = "lblValorObservado";
            this.lblValorObservado.Size = new System.Drawing.Size(123, 17);
            this.lblValorObservado.TabIndex = 3;
            this.lblValorObservado.Text = "Valor observado: *";
            // 
            // lblNivelGravedad
            // 
            this.lblNivelGravedad.AutoSize = true;
            this.lblNivelGravedad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivelGravedad.Location = new System.Drawing.Point(24, 186);
            this.lblNivelGravedad.Name = "lblNivelGravedad";
            this.lblNivelGravedad.Size = new System.Drawing.Size(124, 17);
            this.lblNivelGravedad.TabIndex = 4;
            this.lblNivelGravedad.Text = "Nivel de gravedad:";
            // 
            // btnVerificar
            // 
            this.btnVerificar.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerificar.Location = new System.Drawing.Point(260, 140);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(110, 23);
            this.btnVerificar.TabIndex = 5;
            this.btnVerificar.Text = "Verificar umbral";
            this.btnVerificar.UseVisualStyleBackColor = true;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);
            // 
            // cboEquipo
            // 
            this.cboEquipo.FormattingEnabled = true;
            this.cboEquipo.Location = new System.Drawing.Point(189, 25);
            this.cboEquipo.Name = "cboEquipo";
            this.cboEquipo.Size = new System.Drawing.Size(181, 21);
            this.cboEquipo.TabIndex = 6;
            this.cboEquipo.SelectedIndexChanged += new System.EventHandler(this.cboEquipo_SelectedIndexChanged);
            // 
            // cboComponente
            // 
            this.cboComponente.FormattingEnabled = true;
            this.cboComponente.Location = new System.Drawing.Point(189, 63);
            this.cboComponente.Name = "cboComponente";
            this.cboComponente.Size = new System.Drawing.Size(181, 21);
            this.cboComponente.TabIndex = 7;
            // 
            // cboTipoincidencia
            // 
            this.cboTipoincidencia.FormattingEnabled = true;
            this.cboTipoincidencia.Location = new System.Drawing.Point(189, 107);
            this.cboTipoincidencia.Name = "cboTipoincidencia";
            this.cboTipoincidencia.Size = new System.Drawing.Size(181, 21);
            this.cboTipoincidencia.TabIndex = 8;
            // 
            // txtValorObservado
            // 
            this.txtValorObservado.Location = new System.Drawing.Point(154, 142);
            this.txtValorObservado.Name = "txtValorObservado";
            this.txtValorObservado.Size = new System.Drawing.Size(100, 20);
            this.txtValorObservado.TabIndex = 9;
            this.txtValorObservado.TextChanged += new System.EventHandler(this.txtValorObservado_TextChanged);
            // 
            // btnGrabar
            // 
            this.btnGrabar.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrabar.Location = new System.Drawing.Point(72, 229);
            this.btnGrabar.Name = "btnGrabar";
            this.btnGrabar.Size = new System.Drawing.Size(88, 35);
            this.btnGrabar.TabIndex = 10;
            this.btnGrabar.Text = "Grabar incidencia";
            this.btnGrabar.UseVisualStyleBackColor = true;
            this.btnGrabar.Click += new System.EventHandler(this.btnGrabar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(214, 229);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(99, 35);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // txtNivelGravedad
            // 
            this.txtNivelGravedad.Location = new System.Drawing.Point(154, 186);
            this.txtNivelGravedad.Name = "txtNivelGravedad";
            this.txtNivelGravedad.Size = new System.Drawing.Size(216, 20);
            this.txtNivelGravedad.TabIndex = 12;
            // 
            // RegistrarIncidencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 276);
            this.Controls.Add(this.txtNivelGravedad);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGrabar);
            this.Controls.Add(this.txtValorObservado);
            this.Controls.Add(this.cboTipoincidencia);
            this.Controls.Add(this.cboComponente);
            this.Controls.Add(this.cboEquipo);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.lblNivelGravedad);
            this.Controls.Add(this.lblValorObservado);
            this.Controls.Add(this.lblTipoincidencia);
            this.Controls.Add(this.lblComponente);
            this.Controls.Add(this.lblEquipo);
            this.Name = "RegistrarIncidencias";
            this.Text = "RegistrarIncidencias";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEquipo;
        private System.Windows.Forms.Label lblComponente;
        private System.Windows.Forms.Label lblTipoincidencia;
        private System.Windows.Forms.Label lblValorObservado;
        private System.Windows.Forms.Label lblNivelGravedad;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.ComboBox cboEquipo;
        private System.Windows.Forms.ComboBox cboComponente;
        private System.Windows.Forms.ComboBox cboTipoincidencia;
        private System.Windows.Forms.TextBox txtValorObservado;
        private System.Windows.Forms.Button btnGrabar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TextBox txtNivelGravedad;
    }
}