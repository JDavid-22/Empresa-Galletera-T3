using Analisis_Fallas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using T3_EmpresaGalletera.OrdenPedido;

namespace T3_EmpresaGalletera
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnProgramarOT_Click(object sender, EventArgs e)
        {
            frmProgramarOrdenTrabajo frmOT = new frmProgramarOrdenTrabajo();
            frmOT.Show();
            this.Hide();
        }

        private void btnPlanMantenimiento_Click(object sender, EventArgs e)
        {
            frmPlanMantenimiento frmPlanMantenimiento = new frmPlanMantenimiento();
            frmPlanMantenimiento.Show();
            this.Hide();
        }

        private void btnProgramarOP_Click(object sender, EventArgs e)
        {
            frmEmitirOrdenPedido frmOrdenPedido = new frmEmitirOrdenPedido();
            frmOrdenPedido.Show();
            this.Hide();
        }

        private void btnRegistrarFallas_Click(object sender, EventArgs e)
        {
            Registro_Falla frmRegistroFalla = new Registro_Falla();
            frmRegistroFalla.Show();
            this.Hide();
        }

        private void btnRegistrarIncidencia_Click(object sender, EventArgs e)
        {
            RegistrarIncidencias frmRegistrarIncidencias = new RegistrarIncidencias();
            frmRegistrarIncidencias.Show();
            this.Hide();
        }

        private void btnMantenedorComponente_Click(object sender, EventArgs e)
        {
            MantenedorComponente frmMantenedorComponente = new MantenedorComponente();
            frmMantenedorComponente.Show();
            this.Hide();
        }

        private void btnMantenedorEquipo_Click(object sender, EventArgs e)
        {
            MantenedorEquipo frmMantenedorEquipo = new MantenedorEquipo();
            frmMantenedorEquipo.Show();
            this.Hide();
        }

        private void btnMantenedorNivelGravedad_Click(object sender, EventArgs e)
        {
            MantenedorNivelgravedad frmMantenedorNivelgravedad = new MantenedorNivelgravedad();
            frmMantenedorNivelgravedad.Show();
            this.Hide();
        }

        private void btnMantenedorTipoIncidencia_Click(object sender, EventArgs e)
        {
            MantenedorTipoincidencia frmMantenedorTipoincidencia = new MantenedorTipoincidencia();
            frmMantenedorTipoincidencia.Show();
            this.Hide();
        }

        private void btnMantenedorUmbral_Click(object sender, EventArgs e)
        {
            MantenedorUmbral frmMantenedorUmbral = new MantenedorUmbral();
            frmMantenedorUmbral.Show();
            this.Hide();
        }
    }
}
