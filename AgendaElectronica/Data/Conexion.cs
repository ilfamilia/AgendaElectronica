using System.Data.SqlClient;

namespace AgendaElectronica.Data
{
    public class Conexion
    {
        private readonly string cadenaConexion =
            "Server=.;Database=AgendaElectronicaDB;Trusted_Connection=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}