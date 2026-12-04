namespace T3_EmpresaGalletera
{
    partial class frmPlanMantenimiento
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
            label1 = new Label();
            panel1 = new Panel();
            dtmFecha = new DateTimePicker();
            cmbPrioridad = new ComboBox();
            cmbEquipo = new ComboBox();
            cmbAnalisis = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            dtgAcciones = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            label7 = new Label();
            panel3 = new Panel();
            btnRegistrar = new Button();
            txtObservacion = new TextBox();
            label8 = new Label();
            panel4 = new Panel();
            btnConsultar = new Button();
            btnGrabarPlan = new Button();
            btnNuevoPlan = new Button();
            lblAdvertencia = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgAcciones).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(794, 50);
            label1.TabIndex = 0;
            label1.Text = "Registrar Plan de Mantenimiento Preventivo";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(dtmFecha);
            panel1.Controls.Add(cmbPrioridad);
            panel1.Controls.Add(cmbEquipo);
            panel1.Controls.Add(cmbAnalisis);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(14, 69);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1121, 227);
            panel1.TabIndex = 1;
            // 
            // dtmFecha
            // 
            dtmFecha.Location = new Point(754, 147);
            dtmFecha.Margin = new Padding(3, 4, 3, 4);
            dtmFecha.Name = "dtmFecha";
            dtmFecha.Size = new Size(228, 27);
            dtmFecha.TabIndex = 8;
            // 
            // cmbPrioridad
            // 
            cmbPrioridad.FormattingEnabled = true;
            cmbPrioridad.Location = new Point(754, 71);
            cmbPrioridad.Margin = new Padding(3, 4, 3, 4);
            cmbPrioridad.Name = "cmbPrioridad";
            cmbPrioridad.Size = new Size(228, 28);
            cmbPrioridad.TabIndex = 7;
            // 
            // cmbEquipo
            // 
            cmbEquipo.FormattingEnabled = true;
            cmbEquipo.Location = new Point(246, 151);
            cmbEquipo.Margin = new Padding(3, 4, 3, 4);
            cmbEquipo.Name = "cmbEquipo";
            cmbEquipo.Size = new Size(219, 28);
            cmbEquipo.TabIndex = 6;
            // 
            // cmbAnalisis
            // 
            cmbAnalisis.FormattingEnabled = true;
            cmbAnalisis.Location = new Point(246, 71);
            cmbAnalisis.Margin = new Padding(3, 4, 3, 4);
            cmbAnalisis.Name = "cmbAnalisis";
            cmbAnalisis.Size = new Size(219, 28);
            cmbAnalisis.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F);
            label6.Location = new Point(542, 151);
            label6.Name = "label6";
            label6.Size = new Size(203, 32);
            label6.TabIndex = 4;
            label6.Text = "Fecha de registro:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F);
            label5.Location = new Point(542, 71);
            label5.Name = "label5";
            label5.Size = new Size(114, 32);
            label5.TabIndex = 3;
            label5.Text = "Prioridad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F);
            label4.Location = new Point(17, 151);
            label4.Name = "label4";
            label4.Size = new Size(93, 32);
            label4.TabIndex = 2;
            label4.Text = "Equipo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F);
            label3.Location = new Point(17, 71);
            label3.Name = "label3";
            label3.Size = new Size(193, 32);
            label3.TabIndex = 1;
            label3.Text = "Análisis de fallas:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label2.Location = new Point(17, 12);
            label2.Name = "label2";
            label2.Size = new Size(221, 41);
            label2.TabIndex = 0;
            label2.Text = "Datos del plan";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveBorder;
            panel2.Controls.Add(dtgAcciones);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(14, 320);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1121, 237);
            panel2.TabIndex = 2;
            // 
            // dtgAcciones
            // 
            dtgAcciones.BackgroundColor = SystemColors.ActiveCaption;
            dtgAcciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgAcciones.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dtgAcciones.Location = new Point(27, 59);
            dtgAcciones.Margin = new Padding(3, 4, 3, 4);
            dtgAcciones.Name = "dtgAcciones";
            dtgAcciones.RowHeadersWidth = 51;
            dtgAcciones.Size = new Size(1058, 160);
            dtgAcciones.TabIndex = 2;
            // 
            // Column1
            // 
            Column1.HeaderText = "Componente";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Acción preventiva";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Tiempo parada (Horas/minutos)";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label7.Location = new Point(17, 12);
            label7.Name = "label7";
            label7.Size = new Size(552, 41);
            label7.TabIndex = 1;
            label7.Text = "Acciones Preventivas por componente";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveBorder;
            panel3.Controls.Add(btnRegistrar);
            panel3.Controls.Add(txtObservacion);
            panel3.Controls.Add(label8);
            panel3.Location = new Point(14, 585);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1121, 209);
            panel3.TabIndex = 3;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.ActiveCaption;
            btnRegistrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnRegistrar.Location = new Point(896, 79);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(205, 61);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar observación";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(17, 51);
            txtObservacion.Margin = new Padding(3, 4, 3, 4);
            txtObservacion.Multiline = true;
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(846, 129);
            txtObservacion.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label8.Location = new Point(17, 4);
            label8.Name = "label8";
            label8.Size = new Size(341, 41);
            label8.TabIndex = 2;
            label8.Text = "Observación de ajustes";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveBorder;
            panel4.Controls.Add(btnConsultar);
            panel4.Controls.Add(btnGrabarPlan);
            panel4.Controls.Add(btnNuevoPlan);
            panel4.Controls.Add(lblAdvertencia);
            panel4.Location = new Point(14, 821);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(1121, 139);
            panel4.TabIndex = 4;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = SystemColors.ActiveCaption;
            btnConsultar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnConsultar.Location = new Point(897, 39);
            btnConsultar.Margin = new Padding(3, 4, 3, 4);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(205, 61);
            btnConsultar.TabIndex = 7;
            btnConsultar.Text = "Consultar Planes";
            btnConsultar.UseVisualStyleBackColor = false;
            // 
            // btnGrabarPlan
            // 
            btnGrabarPlan.BackColor = SystemColors.ActiveCaption;
            btnGrabarPlan.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnGrabarPlan.Location = new Point(686, 39);
            btnGrabarPlan.Margin = new Padding(3, 4, 3, 4);
            btnGrabarPlan.Name = "btnGrabarPlan";
            btnGrabarPlan.Size = new Size(205, 61);
            btnGrabarPlan.TabIndex = 6;
            btnGrabarPlan.Text = "Grabar Plan";
            btnGrabarPlan.UseVisualStyleBackColor = false;
            // 
            // btnNuevoPlan
            // 
            btnNuevoPlan.BackColor = SystemColors.ActiveCaption;
            btnNuevoPlan.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnNuevoPlan.Location = new Point(458, 39);
            btnNuevoPlan.Margin = new Padding(3, 4, 3, 4);
            btnNuevoPlan.Name = "btnNuevoPlan";
            btnNuevoPlan.Size = new Size(205, 61);
            btnNuevoPlan.TabIndex = 5;
            btnNuevoPlan.Text = "Nuevo plan";
            btnNuevoPlan.UseVisualStyleBackColor = false;
            // 
            // lblAdvertencia
            // 
            lblAdvertencia.AutoSize = true;
            lblAdvertencia.Location = new Point(17, 56);
            lblAdvertencia.Name = "lblAdvertencia";
            lblAdvertencia.Size = new Size(471, 20);
            lblAdvertencia.TabIndex = 0;
            lblAdvertencia.Text = "advertencia: sellecione un equipo y un análisis de falla para continuar ";
            // 
            // frmPlanMantenimiento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1149, 1004);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPlanMantenimiento";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgAcciones).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private DateTimePicker dtmFecha;
        private ComboBox cmbPrioridad;
        private ComboBox cmbEquipo;
        private ComboBox cmbAnalisis;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Panel panel2;
        private Label label7;
        private DataGridView dtgAcciones;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Panel panel3;
        private Button btnRegistrar;
        private TextBox txtObservacion;
        private Label label8;
        private Panel panel4;
        private Button btnConsultar;
        private Button btnGrabarPlan;
        private Button btnNuevoPlan;
        private Label lblAdvertencia;
    }
}