namespace T3_EmpresaGalletera
{
    internal sealed partial class frmProcesos_OrdenPedido : frmProcesos
    {
        public frmProcesos_OrdenPedido()
        {
            Text = "Procesos - Orden de Pedido";
        }

        // Sobrescribe el método de la clase base y llama al 'Agregar' protegido
        protected override void AgregarOrdenPedido() =>
            Agregar("Programar orden de pedido", () => new OrdenPedido.frmEmitirOrdenPedido());
    }
}