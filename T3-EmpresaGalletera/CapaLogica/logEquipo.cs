using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logEquipo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly logEquipo _instancia = new logEquipo();
        //privado para evitar la instanciación directa
        public static logEquipo Instancia
        {
            get
            {
                return logEquipo._instancia;
            }
        }
        #endregion singleton

        #region metodos

        ///listado
        public List<entEquipo> ListarEquipo()
        {
            return datEquipo.Instancia.ListarEquipo();
        }

        ///inserta
        public void InsertaEquipo(entEquipo Eq)
        {
            Validar(Eq);
            datEquipo.Instancia.InsertarEquipo(Eq);
        }

        //edita
        public void EditaEquipo(entEquipo Eq)
        {
            if (Eq == null || Eq.idEquipo <= 0)
                throw new ArgumentException("Seleccione el equipo que desea modificar.");
            Validar(Eq);
            datEquipo.Instancia.EditarEquipo(Eq);
        }

        //Deshabilita
        public void DeshabilitarEquipo(entEquipo Eq)
        {
            if (Eq == null || Eq.idEquipo <= 0)
                throw new ArgumentException("Seleccione el equipo que desea inhabilitar.");
            datEquipo.Instancia.DeshabilitarEquipo(Eq);
        }

        #endregion metodos

        #region validaciones
        private void Validar(entEquipo Eq)
        {
            if (Eq == null)
                throw new ArgumentException("Los datos del equipo son obligatorios.");
            if (string.IsNullOrWhiteSpace(Eq.codigo))
                throw new ArgumentException("El código del equipo es obligatorio.");
            if (string.IsNullOrWhiteSpace(Eq.nombre))
                throw new ArgumentException("El nombre del equipo es obligatorio.");
            Eq.codigo = Eq.codigo.Trim();
            Eq.nombre = Eq.nombre.Trim();
            if (Eq.codigo.Length > 20)
                throw new ArgumentException("El código no puede superar los 20 caracteres.");
            if (Eq.nombre.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
        }
        #endregion validaciones
    }
}
