using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logOperacion
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly logOperacion _instancia = new logOperacion();
        //privado para evitar la instanciación directa
        public static logOperacion Instancia
        {
            get
            {
                return logOperacion._instancia;
            }
        }
        #endregion singleton

        #region metodos

        ///listado
        public List<entOperacion> ListarOperacion()
        {
            return datOperacion.Instancia.ListarOperacion();
        }

        ///inserta
        public void InsertaOperacion(entOperacion Op)
        {
            Validar(Op);
            datOperacion.Instancia.InsertarOperacion(Op);
        }

        //edita
        public void EditaOperacion(entOperacion Op)
        {
            if (Op == null || Op.idOperacion <= 0)
                throw new ArgumentException("Seleccione la operación que desea modificar.");
            Validar(Op);
            datOperacion.Instancia.EditarOperacion(Op);
        }

        //Deshabilita
        public void DeshabilitarOperacion(entOperacion Op)
        {
            if (Op == null || Op.idOperacion <= 0)
                throw new ArgumentException("Seleccione la operación que desea inhabilitar.");
            datOperacion.Instancia.DeshabilitarOperacion(Op);
        }

        #endregion metodos

        #region validaciones
        private void Validar(entOperacion Op)
        {
            if (Op == null)
                throw new ArgumentException("Los datos de la operación son obligatorios.");
            if (string.IsNullOrWhiteSpace(Op.nombre))
                throw new ArgumentException("El nombre de la operación es obligatorio.");
            Op.nombre = Op.nombre.Trim();
            if (Op.nombre.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
            if (Op.duracionEstimadaMin.HasValue && Op.duracionEstimadaMin.Value <= 0)
                throw new ArgumentException("La duración estimada debe ser mayor que cero.");
        }
        #endregion validaciones
    }
}
