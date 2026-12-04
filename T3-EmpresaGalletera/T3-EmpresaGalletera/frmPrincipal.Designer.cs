namespace T3_EmpresaGalletera
{
    partial class frmPrincipal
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
            btnProgramarOT = new Button();
            btnPlanMantenimiento = new Button();
            btnRegistrarFallas = new Button();
            btnRegistrarIncidencia = new Button();
            btnProgramarOP = new Button();
            label1 = new Label();
            btnMantenedorComponente = new Button();
            btnMantenedorEquipo = new Button();
            btnMantenedorNivelGravedad = new Button();
            btnMantenedorTipoIncidencia = new Button();
            btnMantenedorUmbral = new Button();
            SuspendLayout();
            // 
            // btnProgramarOT
            // 
            btnProgramarOT.BackColor = Color.DarkSalmon;
            btnProgramarOT.Cursor = Cursors.Hand;
            btnProgramarOT.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProgramarOT.Location = new Point(46, 102);
            btnProgramarOT.Name = "btnProgramarOT";
            btnProgramarOT.Size = new Size(188, 73);
            btnProgramarOT.TabIndex = 0;
            btnProgramarOT.Text = "Programar Orden de Trabajo";
            btnProgramarOT.UseVisualStyleBackColor = false;
            btnProgramarOT.Click += btnProgramarOT_Click;
            // 
            // btnPlanMantenimiento
            // 
            btnPlanMantenimiento.BackColor = Color.NavajoWhite;
            btnPlanMantenimiento.Cursor = Cursors.Hand;
            btnPlanMantenimiento.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPlanMantenimiento.Location = new Point(341, 102);
            btnPlanMantenimiento.Name = "btnPlanMantenimiento";
            btnPlanMantenimiento.Size = new Size(163, 73);
            btnPlanMantenimiento.TabIndex = 1;
            btnPlanMantenimiento.Text = "Registrar Plan de Mantenimiento";
            btnPlanMantenimiento.UseVisualStyleBackColor = false;
            btnPlanMantenimiento.Click += btnPlanMantenimiento_Click;
            // 
            // btnRegistrarFallas
            // 
            btnRegistrarFallas.BackColor = Color.PaleTurquoise;
            btnRegistrarFallas.Cursor = Cursors.Hand;
            btnRegistrarFallas.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrarFallas.Location = new Point(46, 247);
            btnRegistrarFallas.Name = "btnRegistrarFallas";
            btnRegistrarFallas.Size = new Size(164, 73);
            btnRegistrarFallas.TabIndex = 2;
            btnRegistrarFallas.Text = "Registrar Análisis de Fallas";
            btnRegistrarFallas.UseVisualStyleBackColor = false;
            btnRegistrarFallas.Click += btnRegistrarFallas_Click;
            // 
            // btnRegistrarIncidencia
            // 
            btnRegistrarIncidencia.BackColor = Color.Thistle;
            btnRegistrarIncidencia.Cursor = Cursors.Hand;
            btnRegistrarIncidencia.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrarIncidencia.Location = new Point(355, 247);
            btnRegistrarIncidencia.Name = "btnRegistrarIncidencia";
            btnRegistrarIncidencia.Size = new Size(130, 73);
            btnRegistrarIncidencia.TabIndex = 3;
            btnRegistrarIncidencia.Text = "Registrar Incidencia";
            btnRegistrarIncidencia.UseVisualStyleBackColor = false;
            btnRegistrarIncidencia.Click += btnRegistrarIncidencia_Click;
            // 
            // btnProgramarOP
            // 
            btnProgramarOP.BackColor = Color.Yellow;
            btnProgramarOP.Cursor = Cursors.Hand;
            btnProgramarOP.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProgramarOP.Location = new Point(604, 102);
            btnProgramarOP.Name = "btnProgramarOP";
            btnProgramarOP.Size = new Size(161, 73);
            btnProgramarOP.TabIndex = 4;
            btnProgramarOP.Text = "Programar Orden de Pedido";
            btnProgramarOP.UseVisualStyleBackColor = false;
            btnProgramarOP.Click += btnProgramarOP_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(252, 38);
            label1.TabIndex = 5;
            label1.Text = "MENÚ PRINCIPAL";
            // 
            // btnMantenedorComponente
            // 
            btnMantenedorComponente.BackColor = Color.PaleGoldenrod;
            btnMantenedorComponente.Cursor = Cursors.Hand;
            btnMantenedorComponente.Location = new Point(604, 247);
            btnMantenedorComponente.Name = "btnMantenedorComponente";
            btnMantenedorComponente.Size = new Size(161, 73);
            btnMantenedorComponente.TabIndex = 6;
            btnMantenedorComponente.Text = "Mantenedor Componente";
            btnMantenedorComponente.UseVisualStyleBackColor = false;
            btnMantenedorComponente.Click += btnMantenedorComponente_Click;
            // 
            // btnMantenedorEquipo
            // 
            btnMantenedorEquipo.BackColor = Color.PaleGoldenrod;
            btnMantenedorEquipo.Cursor = Cursors.Hand;
            btnMantenedorEquipo.Location = new Point(46, 385);
            btnMantenedorEquipo.Name = "btnMantenedorEquipo";
            btnMantenedorEquipo.Size = new Size(161, 73);
            btnMantenedorEquipo.TabIndex = 7;
            btnMantenedorEquipo.Text = "Mantenedor Equipo";
            btnMantenedorEquipo.UseVisualStyleBackColor = false;
            btnMantenedorEquipo.Click += btnMantenedorEquipo_Click;
            // 
            // btnMantenedorNivelGravedad
            // 
            btnMantenedorNivelGravedad.BackColor = Color.PaleGoldenrod;
            btnMantenedorNivelGravedad.Cursor = Cursors.Hand;
            btnMantenedorNivelGravedad.Location = new Point(341, 385);
            btnMantenedorNivelGravedad.Name = "btnMantenedorNivelGravedad";
            btnMantenedorNivelGravedad.Size = new Size(161, 73);
            btnMantenedorNivelGravedad.TabIndex = 8;
            btnMantenedorNivelGravedad.Text = "Mantenedor Nivel de Gravedad";
            btnMantenedorNivelGravedad.UseVisualStyleBackColor = false;
            btnMantenedorNivelGravedad.Click += btnMantenedorNivelGravedad_Click;
            // 
            // btnMantenedorTipoIncidencia
            // 
            btnMantenedorTipoIncidencia.BackColor = Color.PaleGoldenrod;
            btnMantenedorTipoIncidencia.Cursor = Cursors.Hand;
            btnMantenedorTipoIncidencia.Location = new Point(604, 385);
            btnMantenedorTipoIncidencia.Name = "btnMantenedorTipoIncidencia";
            btnMantenedorTipoIncidencia.Size = new Size(161, 73);
            btnMantenedorTipoIncidencia.TabIndex = 9;
            btnMantenedorTipoIncidencia.Text = "Mantenedor Tipo de Incidencia";
            btnMantenedorTipoIncidencia.UseVisualStyleBackColor = false;
            btnMantenedorTipoIncidencia.Click += btnMantenedorTipoIncidencia_Click;
            // 
            // btnMantenedorUmbral
            // 
            btnMantenedorUmbral.BackColor = Color.PaleGoldenrod;
            btnMantenedorUmbral.Cursor = Cursors.Hand;
            btnMantenedorUmbral.Location = new Point(341, 519);
            btnMantenedorUmbral.Name = "btnMantenedorUmbral";
            btnMantenedorUmbral.Size = new Size(161, 73);
            btnMantenedorUmbral.TabIndex = 10;
            btnMantenedorUmbral.Text = "Mantenedor Umbral";
            btnMantenedorUmbral.UseVisualStyleBackColor = false;
            btnMantenedorUmbral.Click += btnMantenedorUmbral_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(819, 615);
            Controls.Add(btnMantenedorUmbral);
            Controls.Add(btnMantenedorTipoIncidencia);
            Controls.Add(btnMantenedorNivelGravedad);
            Controls.Add(btnMantenedorEquipo);
            Controls.Add(btnMantenedorComponente);
            Controls.Add(label1);
            Controls.Add(btnProgramarOP);
            Controls.Add(btnRegistrarIncidencia);
            Controls.Add(btnRegistrarFallas);
            Controls.Add(btnPlanMantenimiento);
            Controls.Add(btnProgramarOT);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProgramarOT;
        private Button btnPlanMantenimiento;
        private Button btnRegistrarFallas;
        private Button btnRegistrarIncidencia;
        private Button btnProgramarOP;
        private Label label1;
        private Button btnMantenedorComponente;
        private Button btnMantenedorEquipo;
        private Button btnMantenedorNivelGravedad;
        private Button btnMantenedorTipoIncidencia;
        private Button btnMantenedorUmbral;
    }
}