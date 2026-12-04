using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Conexion
    {
        //patron de Diseño Singleton
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia
        {
            get { return Conexion._instancia; }
        }


        public SqlConnection ConectarModulo(string catalogo)
        {
            string configurada = Environment.GetEnvironmentVariable(catalogo.ToUpperInvariant() + "_CONEXION");
            if (!string.IsNullOrWhiteSpace(configurada)) return new SqlConnection(configurada);
            var cadena = new SqlConnectionStringBuilder
            {
                DataSource = ".", InitialCatalog = catalogo, IntegratedSecurity = true,
                ApplicationName = "SistemaMantenimiento"
            };
            return new SqlConnection(cadena.ConnectionString);
        }

        public SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog = BaseDatosProyectoEF; Integrated Security=true; TrustServerCertificate=True";
            return cn;
        }
    }
}
