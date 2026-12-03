using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using CapaEntidad.OrdenPedido;

namespace CapaDatos.OrdenPedido
{
    public sealed class datOrdenPedido
    {
        #region Singleton
        private static readonly datOrdenPedido _instancia = new datOrdenPedido();
        public static datOrdenPedido Instancia
        {
            get { return _instancia; }
        }
        private datOrdenPedido() { }
        #endregion

        #region Metodos
        public string Registrar(entOrdenPedido pedido, bool compra)
        {
            var xml = new XElement("detalle", pedido.Detalle.Select(d => new XElement("item",
                new XAttribute("id", d.Id), new XAttribute("cantidad", d.Cantidad))));
            using (var cn = Conexion.Instancia.ConectarModulo("OrdenPedido"))
            using (var cmd = new SqlCommand("dbo.opRegistrarPedido", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OT", SqlDbType.Int).Value = pedido.OT.Id;
                cmd.Parameters.Add("@Detalle", SqlDbType.Xml).Value = xml.ToString();
                cmd.Parameters.Add("@Observacion", SqlDbType.VarChar, 250).Value = (object)pedido.Observacion ?? DBNull.Value;
                cmd.Parameters.Add("@Compra", SqlDbType.Bit).Value = compra;
                cmd.Parameters.Add("@Motivo", SqlDbType.VarChar, 200).Value = (object)pedido.Motivo ?? DBNull.Value;
                cmd.Parameters.Add("@NuevaFecha", SqlDbType.DateTime).Value = (object)pedido.NuevaFecha ?? DBNull.Value;
                cmd.Parameters.Add("@Referencia", SqlDbType.VarChar, 17).Value = pedido.Referencia;
                cn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("Falta la confirmación del registro.");
                    return reader["Codigo"] + " · " + reader["Estado"];
                }
            }
        }
        #endregion
    }
}
