using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T3_EmpresaGalletera
{
    public partial class frmDeteccion_Incidencia : Form
    {
        public frmDeteccion_Incidencia()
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
