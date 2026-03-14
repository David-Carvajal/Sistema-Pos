using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Transactions;


namespace SistemaPos.ConexionBaseDatos
{
    public class ConexionBD
    {
        public string NombreServidor = "DAVINCHO\\SQLEXPRESS";
        public string BaseDatos = "SurtiExpress83";
        public string Usuario;
        public string Contraseña;
        public bool Esautenticacionwindows;

        public SqlConnection conexion { get; private set; }

        public void abrirConexion()
        {
            string conexionstring = $"Persist Security Info=False;Trusted_Connection=True; server={NombreServidor}; database={BaseDatos}; Encrypt=False;";
            conexion = new SqlConnection(conexionstring);
            conexion.Open();

        }
        public void Cerrar()
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        public int EjecutarComandoSql(string strcomandosql)
        {
            SqlCommand cmd = new SqlCommand(strcomandosql);
            cmd.Connection = conexion;  

            cmd.CommandType = CommandType.Text;
            return cmd.ExecuteNonQuery();
        }

        public IDataReader EjecutarConsultaSql(string strcomandosql)
        {
            SqlCommand cmd = new SqlCommand(strcomandosql);
            cmd.Connection = conexion;

            cmd.CommandType = CommandType.Text;
            return cmd.ExecuteReader();
        }

        public IDataReader EjecutarProcedimientoAlmacenado(string comandosql, SqlParameter[] parametros)
        {
            SqlCommand comando = new SqlCommand(comandosql);

            comando.Connection = conexion;
            comando.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter parametro in parametros)
            {
                comando.Parameters.Add(parametro);
            }

            return comando.ExecuteReader();
        }
    }
}
