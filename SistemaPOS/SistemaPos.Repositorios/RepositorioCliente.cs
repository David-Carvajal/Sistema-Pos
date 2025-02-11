using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioCliente : RepositorioBase 
    {
        public RepositorioCliente()
        {
            
        }

        public List<Cliente> Consultar(string NombreCliente, string NumeroIdentificacion)
        {
            string strconsulta = ("SELECT c.*, u.NombreUsuario, t.Siglas " +
                "FROM Cliente c INNER JOIN Usuario u ON c.IdUsuario = u.IdUsuario " +
                $"INNER JOIN TipoIdentificacion t ON c.IdTipoIdentificacion = t.IdTipoIdentificacion WHERE NombreCliente LIKE '%{NombreCliente}%' " +
                $"AND c.NumeroIdentificacion LIKE '%{NumeroIdentificacion}%'");

           
            var reader = conexion.EjecutarConsultaSql(strconsulta);

            List<Cliente> listaCliente = new List<Cliente>();

            while (reader.Read())
            {
                Cliente Cliente = new Cliente(reader);
                listaCliente.Add(Cliente);
            }

            reader.Close();

            return listaCliente;
        }
        public Cliente ClienteGenerico(string clienteGenerico)
        {
            Cliente cliente = null;

            var reader = conexion.EjecutarConsultaSql("SELECT c.*, u.NombreUsuario, t.Siglas " +
                "FROM Cliente c INNER JOIN Usuario u ON c.IdUsuario = u.IdUsuario " +
                $"INNER JOIN TipoIdentificacion t ON c.IdTipoIdentificacion = t.IdTipoIdentificacion WHERE c.NombreCliente='{clienteGenerico}'");

            while (reader.Read())
            {
                cliente = new Cliente(reader);
            }
            reader.Close();
            return cliente;
        }
        public int Insertar(Cliente registro)
        {
            return conexion.EjecutarComandoSql($"INSERT INTO Cliente (NombreCliente,NumeroIdentificacion,CorreoElectronico,TelefonoCliente,IdTipoIdentificacion,IdUsuario) " +
                $"Values('{registro.NombreCliente}','{registro.NumeroIdentificacion}','{registro.CorreoElectronico}','{registro.TelefonoCliente}',{registro.TipoIdentificacion.IdTipoIdentificacion},{registro.Usuario.IdUsuario})");
        }

        public int Modificar(Cliente registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE Cliente SET NombreCliente='{registro.NombreCliente}',NumeroIdentificacion='{registro.NumeroIdentificacion}',CorreoElectronico='{registro.CorreoElectronico}',TelefonoCliente='{registro.TelefonoCliente}',IdTipoIdentificacion={registro.TipoIdentificacion.IdTipoIdentificacion},IdUsuario={registro.Usuario.IdUsuario} WHERE IdCliente ={registro.IdCliente}");
        }

        public int Eliminar(int IdCliente)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM Cliente WHERE IdCliente ={IdCliente}");
        }
    }
}
