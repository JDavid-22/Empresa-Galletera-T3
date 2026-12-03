namespace T3_EmpresaGalletera
{
    internal sealed partial class frmProcesos : Form
    {
        private readonly FlowLayoutPanel opciones = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(16)
        };

        internal frmProcesos()
        {
            Text = "Mantenimiento";
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(opciones);
            Agregar("Programar orden de trabajo", () => new frmProgramarOrdenTrabajo());
            AgregarOrdenPedido();
            AgregarCierreOT();
        }

        partial void AgregarOrdenPedido();
        partial void AgregarCierreOT();

        private void Agregar(string texto, Func<Form> crear)
        {
            var boton = new Button { Text = texto, Width = 260, Height = 40 };
            boton.Click += (s, e) =>
            {
                using (Form formulario = crear()) formulario.ShowDialog(this);
            };
            opciones.Controls.Add(boton);
        }
    }
}
