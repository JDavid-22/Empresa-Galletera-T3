
namespace CapaEntidad.OrdenPedido
{
    public class entComponente
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Unidad { get; set; }
        public int Stock { get; set; }
        public long Disponible { get; set; }
        public override string ToString() => Codigo + " · " + Descripcion + " (" + Unidad + ")";
    }
}
