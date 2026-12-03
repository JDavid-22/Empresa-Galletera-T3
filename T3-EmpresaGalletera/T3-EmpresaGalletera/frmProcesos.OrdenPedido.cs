namespace T3_EmpresaGalletera
{
    internal sealed partial class frmProcesos
    {
        partial void AgregarOrdenPedido() => Agregar("Programar orden de pedido", () => new OrdenPedido.frmEmitirOrdenPedido());
    }
}
