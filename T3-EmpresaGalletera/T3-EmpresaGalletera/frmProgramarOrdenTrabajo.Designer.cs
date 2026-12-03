namespace T3_EmpresaGalletera
{
    partial class frmProgramarOrdenTrabajo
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
            groupBox1 = new GroupBox();
            cbbTipoOT = new ComboBox();
            label1 = new Label();
            grbOTPreventiva = new GroupBox();
            cbbPlanMantenimiento = new ComboBox();
            dgvOperacionEquipo = new DataGridView();
            label2 = new Label();
            grbOTCorrectiva = new GroupBox();
            cbbEquipo = new ComboBox();
            dgvOperacionesCorrectivas = new DataGridView();
            rtbMotivo = new RichTextBox();
            label4 = new Label();
            label3 = new Label();
            groupBox4 = new GroupBox();
            txtHoraFin = new TextBox();
            txtHoraInicio = new TextBox();
            dtpFecha = new DateTimePicker();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            groupBox5 = new GroupBox();
            txtTecnicoAsignado = new TextBox();
            label10 = new Label();
            lblTecnicoOcupado = new Label();
            dgvTecnicos = new DataGridView();
            cbbEspecialidad = new ComboBox();
            label8 = new Label();
            btnCancelar = new Button();
            btnGrabarOT = new Button();
            groupBox1.SuspendLayout();
            grbOTPreventiva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOperacionEquipo).BeginInit();
            grbOTCorrectiva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOperacionesCorrectivas).BeginInit();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTecnicos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbbTipoOT);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1258, 79);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tipo de Orden de Trabajo";
            // 
            // cbbTipoOT
            // 
            cbbTipoOT.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbTipoOT.FormattingEnabled = true;
            cbbTipoOT.Location = new Point(360, 40);
            cbbTipoOT.Name = "cbbTipoOT";
            cbbTipoOT.Size = new Size(247, 31);
            cbbTipoOT.TabIndex = 1;
            cbbTipoOT.SelectedIndexChanged += cbbTipoOT_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(356, 17);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 0;
            label1.Text = "Tipo de OT *";
            // 
            // grbOTPreventiva
            // 
            grbOTPreventiva.Controls.Add(cbbPlanMantenimiento);
            grbOTPreventiva.Controls.Add(dgvOperacionEquipo);
            grbOTPreventiva.Controls.Add(label2);
            grbOTPreventiva.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbOTPreventiva.Location = new Point(12, 97);
            grbOTPreventiva.Name = "grbOTPreventiva";
            grbOTPreventiva.Size = new Size(697, 407);
            grbOTPreventiva.TabIndex = 1;
            grbOTPreventiva.TabStop = false;
            grbOTPreventiva.Text = "OT Preventiva";
            // 
            // cbbPlanMantenimiento
            // 
            cbbPlanMantenimiento.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbPlanMantenimiento.FormattingEnabled = true;
            cbbPlanMantenimiento.Location = new Point(24, 48);
            cbbPlanMantenimiento.Name = "cbbPlanMantenimiento";
            cbbPlanMantenimiento.Size = new Size(525, 31);
            cbbPlanMantenimiento.TabIndex = 5;
            cbbPlanMantenimiento.SelectedIndexChanged += cbbPlanMantenimiento_SelectedIndexChanged;
            // 
            // dgvOperacionEquipo
            // 
            dgvOperacionEquipo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOperacionEquipo.Location = new Point(24, 92);
            dgvOperacionEquipo.Name = "dgvOperacionEquipo";
            dgvOperacionEquipo.RowHeadersWidth = 51;
            dgvOperacionEquipo.Size = new Size(657, 298);
            dgvOperacionEquipo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 26);
            label2.Name = "label2";
            label2.Size = new Size(228, 20);
            label2.TabIndex = 1;
            label2.Text = "Plan de Mantenimiento Vigente *";
            // 
            // grbOTCorrectiva
            // 
            grbOTCorrectiva.Controls.Add(cbbEquipo);
            grbOTCorrectiva.Controls.Add(dgvOperacionesCorrectivas);
            grbOTCorrectiva.Controls.Add(rtbMotivo);
            grbOTCorrectiva.Controls.Add(label4);
            grbOTCorrectiva.Controls.Add(label3);
            grbOTCorrectiva.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbOTCorrectiva.Location = new Point(715, 97);
            grbOTCorrectiva.Name = "grbOTCorrectiva";
            grbOTCorrectiva.Size = new Size(555, 407);
            grbOTCorrectiva.TabIndex = 2;
            grbOTCorrectiva.TabStop = false;
            grbOTCorrectiva.Text = "OT Correctiva";
            // 
            // cbbEquipo
            // 
            cbbEquipo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbEquipo.FormattingEnabled = true;
            cbbEquipo.Location = new Point(23, 48);
            cbbEquipo.Name = "cbbEquipo";
            cbbEquipo.Size = new Size(476, 31);
            cbbEquipo.TabIndex = 6;
            // 
            // dgvOperacionesCorrectivas
            // 
            dgvOperacionesCorrectivas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOperacionesCorrectivas.Location = new Point(23, 198);
            dgvOperacionesCorrectivas.Name = "dgvOperacionesCorrectivas";
            dgvOperacionesCorrectivas.RowHeadersWidth = 51;
            dgvOperacionesCorrectivas.Size = new Size(513, 192);
            dgvOperacionesCorrectivas.TabIndex = 6;
            // 
            // rtbMotivo
            // 
            rtbMotivo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbMotivo.Location = new Point(23, 115);
            rtbMotivo.Name = "rtbMotivo";
            rtbMotivo.Size = new Size(513, 73);
            rtbMotivo.TabIndex = 5;
            rtbMotivo.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(23, 92);
            label4.Name = "label4";
            label4.Size = new Size(136, 20);
            label4.TabIndex = 4;
            label4.Text = "Motivo de la falla *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(23, 26);
            label3.Name = "label3";
            label3.Size = new Size(129, 20);
            label3.TabIndex = 2;
            label3.Text = "Equipo afectado *";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtHoraFin);
            groupBox4.Controls.Add(txtHoraInicio);
            groupBox4.Controls.Add(dtpFecha);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label5);
            groupBox4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(12, 510);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1258, 93);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Programación";
            // 
            // txtHoraFin
            // 
            txtHoraFin.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoraFin.Location = new Point(669, 49);
            txtHoraFin.Name = "txtHoraFin";
            txtHoraFin.Size = new Size(266, 27);
            txtHoraFin.TabIndex = 7;
            // 
            // txtHoraInicio
            // 
            txtHoraInicio.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoraInicio.Location = new Point(358, 49);
            txtHoraInicio.Name = "txtHoraInicio";
            txtHoraInicio.Size = new Size(266, 27);
            txtHoraInicio.TabIndex = 6;
            // 
            // dtpFecha
            // 
            dtpFecha.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Location = new Point(22, 49);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(291, 27);
            dtpFecha.TabIndex = 5;
            dtpFecha.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(358, 26);
            label7.Name = "label7";
            label7.Size = new Size(113, 20);
            label7.TabIndex = 4;
            label7.Text = "Hora de inicio *";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(669, 26);
            label6.Name = "label6";
            label6.Size = new Size(94, 20);
            label6.TabIndex = 3;
            label6.Text = "Hora de fin *";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(22, 26);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 2;
            label5.Text = "Fecha *";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(txtTecnicoAsignado);
            groupBox5.Controls.Add(label10);
            groupBox5.Controls.Add(lblTecnicoOcupado);
            groupBox5.Controls.Add(dgvTecnicos);
            groupBox5.Controls.Add(cbbEspecialidad);
            groupBox5.Controls.Add(label8);
            groupBox5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox5.Location = new Point(12, 609);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(1258, 308);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Técnico especialista";
            // 
            // txtTecnicoAsignado
            // 
            txtTecnicoAsignado.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTecnicoAsignado.Location = new Point(24, 265);
            txtTecnicoAsignado.Name = "txtTecnicoAsignado";
            txtTecnicoAsignado.Size = new Size(495, 30);
            txtTecnicoAsignado.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(22, 242);
            label10.Name = "label10";
            label10.Size = new Size(124, 20);
            label10.TabIndex = 7;
            label10.Text = "Técnico asignado";
            // 
            // lblTecnicoOcupado
            // 
            lblTecnicoOcupado.AutoSize = true;
            lblTecnicoOcupado.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTecnicoOcupado.Location = new Point(24, 213);
            lblTecnicoOcupado.Name = "lblTecnicoOcupado";
            lblTecnicoOcupado.Size = new Size(130, 20);
            lblTecnicoOcupado.TabIndex = 6;
            lblTecnicoOcupado.Text = "Cruce de horarios";
            // 
            // dgvTecnicos
            // 
            dgvTecnicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTecnicos.Location = new Point(24, 86);
            dgvTecnicos.Name = "dgvTecnicos";
            dgvTecnicos.RowHeadersWidth = 51;
            dgvTecnicos.Size = new Size(1215, 124);
            dgvTecnicos.TabIndex = 5;
            dgvTecnicos.CellClick += dgvTecnicos_CellClick;
            // 
            // cbbEspecialidad
            // 
            cbbEspecialidad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbEspecialidad.FormattingEnabled = true;
            cbbEspecialidad.Location = new Point(24, 49);
            cbbEspecialidad.Name = "cbbEspecialidad";
            cbbEspecialidad.Size = new Size(424, 31);
            cbbEspecialidad.TabIndex = 4;
            cbbEspecialidad.SelectedIndexChanged += cbbEspecialidad_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(22, 26);
            label8.Name = "label8";
            label8.Size = new Size(103, 20);
            label8.TabIndex = 3;
            label8.Text = "Especialidad *";
            // 
            // btnCancelar
            // 
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(884, 923);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(111, 35);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGrabarOT
            // 
            btnGrabarOT.BackColor = SystemColors.Highlight;
            btnGrabarOT.Cursor = Cursors.Hand;
            btnGrabarOT.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGrabarOT.ForeColor = SystemColors.ButtonHighlight;
            btnGrabarOT.Location = new Point(1054, 923);
            btnGrabarOT.Name = "btnGrabarOT";
            btnGrabarOT.Size = new Size(216, 35);
            btnGrabarOT.TabIndex = 6;
            btnGrabarOT.Text = "Grabar Orden de Trabajo";
            btnGrabarOT.UseVisualStyleBackColor = false;
            btnGrabarOT.Click += btnGrabarOT_Click;
            // 
            // frmProgramarOrdenTrabajo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 963);
            Controls.Add(btnGrabarOT);
            Controls.Add(btnCancelar);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(grbOTCorrectiva);
            Controls.Add(grbOTPreventiva);
            Controls.Add(groupBox1);
            Name = "frmProgramarOrdenTrabajo";
            Text = "frmProgramarOrdenTrabajo";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grbOTPreventiva.ResumeLayout(false);
            grbOTPreventiva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOperacionEquipo).EndInit();
            grbOTCorrectiva.ResumeLayout(false);
            grbOTCorrectiva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOperacionesCorrectivas).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTecnicos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cbbTipoOT;
        private Label label1;
        private GroupBox grbOTPreventiva;
        private TextBox aafa;
        private Label label2;
        private GroupBox grbOTCorrectiva;
        private DataGridView dataGridView1;
        private RichTextBox richTextBox1;
        private Label label4;
        private TextBox textBox2;
        private Label label3;
        private DataGridView dataGridView2;
        private GroupBox groupBox4;
        private Label label7;
        private Label label6;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private TextBox txtHoraFin;
        private TextBox txtHoraInicio;
        private GroupBox groupBox5;
        private ComboBox cbbEspecialidad;
        private Label label8;
        private DataGridView dgvTecnicos;
        private TextBox txtTecnicoAsignado;
        private Label label10;
        private Label lblTecnicoOcupado;
        private Button btnCancelar;
        private Button btnGrabarOT;
        private ComboBox cbbPlanMantenimiento;
        private ComboBox cbbEquipo;
        private System.Windows.Forms.DataGridView dgvOperacionEquipo;
        private System.Windows.Forms.DataGridView dgvOperacionesCorrectivas;
        private System.Windows.Forms.RichTextBox rtbMotivo;
        private System.Windows.Forms.DateTimePicker dtpFecha;
    }
}