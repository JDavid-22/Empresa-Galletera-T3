using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logTecnico
    {
        #region sigleton
        //Patron Singleton
        // Variable estática para la instancia
        private static readonly logTecnico _instancia = new logTecnico();
        //privado para evitar la instanciación directa
        public static logTecnico Instancia
        {
            get
            {
                return logTecnico._instancia;
            }
        }
        #endregion singleton

        #region metodos

        ///listado
        public List<entTecnico> ListarTecnico()
        {
            return datTecnico.Instancia.ListarTecnico();
        }

        ///listado de especialidades (para el combo)
        public List<string> ListarEspecialidades()
        {
            return datTecnico.Instancia.ListarEspecialidades();
        }

        ///listado de técnicos según especialidad
        public List<entTecnico> ListarTecnicoPorEspecialidad(string especialidad)
        {
            if (string.IsNullOrWhiteSpace(especialidad))
                throw new ArgumentException("Seleccione la especialidad requerida.");
            return datTecnico.Instancia.ListarTecnicoPorEspecialidad(especialidad.Trim());
        }

        ///verifica si el técnico está libre en la fecha y ventana horaria (true = disponible)
        public Boolean VerificarDisponibilidadTecnico(int idTecnico, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            if (idTecnico <= 0)
                throw new ArgumentException("Seleccione un técnico.");
            if (horaFin <= horaInicio)
                throw new ArgumentException("La hora de fin debe ser mayor que la hora de inicio.");
            return datTecnico.Instancia.VerificarDisponibilidadTecnico(idTecnico, fecha, horaInicio, horaFin);
        }

        ///inserta
        public void InsertaTecnico(entTecnico Tec)
        {
            Validar(Tec);
            datTecnico.Instancia.InsertarTecnico(Tec);
        }

        //edita
        public void EditaTecnico(entTecnico Tec)
        {
            if (Tec == null || Tec.idTecnico <= 0)
                throw new ArgumentException("Seleccione el técnico que desea modificar.");
            Validar(Tec);
            datTecnico.Instancia.EditarTecnico(Tec);
        }

        //Deshabilita
        public void DeshabilitarTecnico(entTecnico Tec)
        {
            if (Tec == null || Tec.idTecnico <= 0)
                throw new ArgumentException("Seleccione el técnico que desea inhabilitar.");
            datTecnico.Instancia.DeshabilitarTecnico(Tec);
        }

        #endregion metodos

        #region validaciones
        private void Validar(entTecnico Tec)
        {
            if (Tec == null)
                throw new ArgumentException("Los datos del técnico son obligatorios.");
            if (string.IsNullOrWhiteSpace(Tec.nombres))
                throw new ArgumentException("Los nombres del técnico son obligatorios.");
            if (string.IsNullOrWhiteSpace(Tec.apellidos))
                throw new ArgumentException("Los apellidos del técnico son obligatorios.");
            if (string.IsNullOrWhiteSpace(Tec.especialidad))
                throw new ArgumentException("La especialidad del técnico es obligatoria.");

            Tec.nombres = Tec.nombres.Trim();
            Tec.apellidos = Tec.apellidos.Trim();
            Tec.especialidad = Tec.especialidad.Trim();

            string dni = (Tec.dni ?? "").Trim();
            if (dni.Length != 8 || !dni.All(char.IsDigit))
                throw new ArgumentException("El DNI debe tener 8 dígitos numéricos.");
            Tec.dni = dni;

            if (Tec.nombres.Length > 80 || Tec.apellidos.Length > 80)
                throw new ArgumentException("Nombres y apellidos no pueden superar los 80 caracteres.");
            if (Tec.especialidad.Length > 50)
                throw new ArgumentException("La especialidad no puede superar los 50 caracteres.");
        }
        #endregion validaciones
    }
}
