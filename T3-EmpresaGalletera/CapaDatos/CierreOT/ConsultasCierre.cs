using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using CapaEntidad.CierreOT;

namespace CapaDatos.CierreOT
{
    public sealed class ConsultasCierre
    {
        public static ConsultasCierre Instancia { get; } = new ConsultasCierre();
        private ConsultasCierre() { }
        public SqlConnection Conectar() =>
            Conexion.Instancia.ConectarModulo("CierreOT");

        internal DataTable Consultar(string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = Conectar())
            using (SqlCommand cmd = new SqlCommand("dbo." + procedimiento, cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    var tabla = new DataTable();
                    if (dr.FieldCount > 0) tabla.Load(dr);
                    return tabla;
                }
            }
        }

        internal static SqlParameter Entero(string nombre, int? valor) =>
            new SqlParameter(nombre, SqlDbType.Int) { Value = (object)valor ?? DBNull.Value };

        internal static SqlParameter Texto(string nombre, string valor, int longitud) =>
            new SqlParameter(nombre, SqlDbType.VarChar, longitud) { Value = (object)valor ?? DBNull.Value };

        internal static SqlParameter Decimal(string nombre, decimal? valor, byte precision) =>
            new SqlParameter(nombre, SqlDbType.Decimal) { Scale = 2, Precision = precision, Value = (object)valor ?? DBNull.Value };

        internal static SqlParameter Detalle(IEnumerable<entCantidad> lineas)
        {
            var xml = new XElement("detalle", lineas.Select(x => new XElement("item",
                new XAttribute("id", x.Id), new XAttribute("cantidad", x.Cantidad))));
            return new SqlParameter("@Detalle", SqlDbType.Xml) { Value = xml.ToString() };
        }
    }
}
