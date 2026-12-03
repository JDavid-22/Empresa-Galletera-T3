using Detección_Automática_de_Incidencias;

namespace T3_EmpresaGalletera
{
    public partial class frmPrincipal :Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnEquipo_Click(object sender, EventArgs e)
        {
            new MantenedorEquipo().ShowDialog();
        }

        private void btnComponente_Click(object sender, EventArgs e)
        {
            new MantenedorComponente().ShowDialog();
        }

        private void btnUmbral_Click(object sender, EventArgs e)
        {
            new MantenedorUmbral().ShowDialog();
        }

        private void btnTipoincidencia_Click(object sender, EventArgs e)
        {
            new MantenedorTipoincidencia().ShowDialog();
        }

        private void btnNivelgravedad_Click(object sender, EventArgs e)
        {
            new MantenedorNivelgravedad().ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRegistrarIncidencia_Click(object sender, EventArgs e)
        {
            new RegistrarIncidencias().ShowDialog();
        }
    }
}
