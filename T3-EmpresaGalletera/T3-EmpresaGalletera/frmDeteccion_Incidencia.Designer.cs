namespace T3_EmpresaGalletera
{
    partial class frmDeteccion_Incidencia
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grupMantenedores = new System.Windows.Forms.GroupBox();
            this.btnNivelgravedad = new System.Windows.Forms.Button();
            this.btnTipoincidencia = new System.Windows.Forms.Button();
            this.btnUmbral = new System.Windows.Forms.Button();
            this.btnComponente = new System.Windows.Forms.Button();
            this.btnEquipo = new System.Windows.Forms.Button();
            this.grupCore = new System.Windows.Forms.GroupBox();
            this.btnRegistrarIncidencia = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grupMantenedores.SuspendLayout();
            this.grupCore.SuspendLayout();
            this.SuspendLayout();
            // 
            // grupMantenedores
            // 
            this.grupMantenedores.Controls.Add(this.btnNivelgravedad);
            this.grupMantenedores.Controls.Add(this.btnTipoincidencia);
            this.grupMantenedores.Controls.Add(this.btnUmbral);
            this.grupMantenedores.Controls.Add(this.btnComponente);
            this.grupMantenedores.Controls.Add(this.btnEquipo);
            this.grupMantenedores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grupMantenedores.Location = new System.Drawing.Point(14, 14);
            this.grupMantenedores.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grupMantenedores.Name = "grupMantenedores";
            this.grupMantenedores.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grupMantenedores.Size = new System.Drawing.Size(217, 238);
            this.grupMantenedores.TabIndex = 0;
            this.grupMantenedores.TabStop = false;
            this.grupMantenedores.Text = "Mantenedores";
            // 
            // btnNivelgravedad
            // 
            this.btnNivelgravedad.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNivelgravedad.Location = new System.Drawing.Point(18, 204);
            this.btnNivelgravedad.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnNivelgravedad.Name = "btnNivelgravedad";
            this.btnNivelgravedad.Size = new System.Drawing.Size(176, 27);
            this.btnNivelgravedad.TabIndex = 4;
            this.btnNivelgravedad.Text = "Niveles de Gravedad";
            this.btnNivelgravedad.UseVisualStyleBackColor = true;
            this.btnNivelgravedad.Click += new System.EventHandler(this.btnNivelgravedad_Click);
            // 
            // btnTipoincidencia
            // 
            this.btnTipoincidencia.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTipoincidencia.Location = new System.Drawing.Point(18, 156);
            this.btnTipoincidencia.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnTipoincidencia.Name = "btnTipoincidencia";
            this.btnTipoincidencia.Size = new System.Drawing.Size(176, 27);
            this.btnTipoincidencia.TabIndex = 3;
            this.btnTipoincidencia.Text = "Tipo de Incidencia";
            this.btnTipoincidencia.UseVisualStyleBackColor = true;
            this.btnTipoincidencia.Click += new System.EventHandler(this.btnTipoincidencia_Click);
            // 
            // btnUmbral
            // 
            this.btnUmbral.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUmbral.Location = new System.Drawing.Point(18, 110);
            this.btnUmbral.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnUmbral.Name = "btnUmbral";
            this.btnUmbral.Size = new System.Drawing.Size(176, 27);
            this.btnUmbral.TabIndex = 2;
            this.btnUmbral.Text = "Umbral de Tolerancia";
            this.btnUmbral.UseVisualStyleBackColor = true;
            this.btnUmbral.Click += new System.EventHandler(this.btnUmbral_Click);
            // 
            // btnComponente
            // 
            this.btnComponente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComponente.Location = new System.Drawing.Point(18, 66);
            this.btnComponente.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnComponente.Name = "btnComponente";
            this.btnComponente.Size = new System.Drawing.Size(176, 27);
            this.btnComponente.TabIndex = 1;
            this.btnComponente.Text = "Componente";
            this.btnComponente.UseVisualStyleBackColor = true;
            this.btnComponente.Click += new System.EventHandler(this.btnComponente_Click);
            // 
            // btnEquipo
            // 
            this.btnEquipo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEquipo.Location = new System.Drawing.Point(18, 22);
            this.btnEquipo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnEquipo.Name = "btnEquipo";
            this.btnEquipo.Size = new System.Drawing.Size(176, 27);
            this.btnEquipo.TabIndex = 0;
            this.btnEquipo.Text = "Equipos";
            this.btnEquipo.UseVisualStyleBackColor = true;
            this.btnEquipo.Click += new System.EventHandler(this.btnEquipo_Click);
            // 
            // grupCore
            // 
            this.grupCore.Controls.Add(this.btnRegistrarIncidencia);
            this.grupCore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grupCore.Location = new System.Drawing.Point(246, 14);
            this.grupCore.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grupCore.Name = "grupCore";
            this.grupCore.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grupCore.Size = new System.Drawing.Size(217, 238);
            this.grupCore.TabIndex = 1;
            this.grupCore.TabStop = false;
            this.grupCore.Text = "Incidencia";
            // 
            // btnRegistrarIncidencia
            // 
            this.btnRegistrarIncidencia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrarIncidencia.Location = new System.Drawing.Point(22, 110);
            this.btnRegistrarIncidencia.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnRegistrarIncidencia.Name = "btnRegistrarIncidencia";
            this.btnRegistrarIncidencia.Size = new System.Drawing.Size(175, 27);
            this.btnRegistrarIncidencia.TabIndex = 0;
            this.btnRegistrarIncidencia.Text = "Registrar incidencia";
            this.btnRegistrarIncidencia.UseVisualStyleBackColor = true;
            this.btnRegistrarIncidencia.Click += new System.EventHandler(this.btnRegistrarIncidencia_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(31, 258);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(412, 52);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // frmDeteccion_Incidencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 328);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.grupCore);
            this.Controls.Add(this.grupMantenedores);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmDeteccion_Incidencia";
            this.Text = "Detección Automática de Incidencias";
            this.grupMantenedores.ResumeLayout(false);
            this.grupCore.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grupMantenedores;
        private System.Windows.Forms.Button btnEquipo;
        private System.Windows.Forms.GroupBox grupCore;
        private System.Windows.Forms.Button btnNivelgravedad;
        private System.Windows.Forms.Button btnTipoincidencia;
        private System.Windows.Forms.Button btnUmbral;
        private System.Windows.Forms.Button btnComponente;
        private System.Windows.Forms.Button btnRegistrarIncidencia;
        private System.Windows.Forms.Button btnSalir;
    }
}

