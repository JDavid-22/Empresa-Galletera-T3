namespace CapaEntidad.CierreOT
{
    public class entOrdenTrabajoCierre
    {
        public int Origen { get; set; }
        public int LocalID { get; set; }
        public int Revision { get; set; }
        public string Codigo { get; set; }
        public string Equipo { get; set; }
        public string Estado { get; set; }
        public override string ToString() => Codigo + " · " + Equipo + " · " + Estado;
    }
}
