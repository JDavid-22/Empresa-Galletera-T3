namespace T3_EmpresaGalletera
{
    internal sealed partial class frmProcesos
    {
        partial void AgregarCierreOT() => Agregar("Orden de salida y cierre de OT", () => new CierreOT.frmCierreOT());
    }
}
