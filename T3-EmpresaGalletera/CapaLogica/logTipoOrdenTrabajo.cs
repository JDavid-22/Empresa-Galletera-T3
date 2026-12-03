using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logTipoOrdenTrabajo
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly logTipoOrdenTrabajo _instancia = new logTipoOrdenTrabajo();
        //privado para evitar la instanciación directa
        public static logTipoOrdenTrabajo Instancia
        {
            get
            {
                return logTipoOrdenTrabajo._instancia;
            }
        }
        #endregion singleton

        #region metodos

        ///listado
        public List<entTipoOrdenTrabajo> ListarTipoOrdenTrabajo()
        {
            return datTipoOrdenTrabajo.Instancia.ListarTipoOrdenTrabajo();
        }

        ///inserta
        public void InsertaTipoOrdenTrabajo(entTipoOrdenTrabajo Tipo)
        {
            Validar(Tipo);
            datTipoOrdenTrabajo.Instancia.InsertarTipoOrdenTrabajo(Tipo);
        }

        //edita
        public void EditaTipoOrdenTrabajo(entTipoOrdenTrabajo Tipo)
        {
            if (Tipo == null || Tipo.idTipoOrdenTrabajo <= 0)
                throw new ArgumentException("Seleccione el tipo de orden de trabajo que desea modificar.");
            Validar(Tipo);
            datTipoOrdenTrabajo.Instancia.EditarTipoOrdenTrabajo(Tipo);
        }

        //Deshabilita
        public void DeshabilitarTipoOrdenTrabajo(entTipoOrdenTrabajo Tipo)
        {
            if (Tipo == null || Tipo.idTipoOrdenTrabajo <= 0)
                throw new ArgumentException("Seleccione el tipo de orden de trabajo que desea inhabilitar.");
            datTipoOrdenTrabajo.Instancia.DeshabilitarTipoOrdenTrabajo(Tipo);
        }

        #endregion metodos

        #region validaciones
        private void Validar(entTipoOrdenTrabajo Tipo)
        {
            if (Tipo == null)
                throw new ArgumentException("Los datos del tipo de orden de trabajo son obligatorios.");
            if (string.IsNullOrWhiteSpace(Tipo.nombre))
                throw new ArgumentException("El nombre del tipo de orden de trabajo es obligatorio.");
            Tipo.nombre = Tipo.nombre.Trim();
            if (Tipo.nombre.Length > 50)
                throw new ArgumentException("El nombre no puede superar los 50 caracteres.");
        }
        #endregion validaciones
    }
}
