namespace CapaEntidad
{
    public class EntEquipos
    {
        public int EquiposID { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public string tipo { get; set; }
        public string ubicacion { get; set; }
        public string estado { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string NumeroSerie { get; set; }

        public override string ToString()
        {
            return codigo + " - " + nombre;
        }
    }
}