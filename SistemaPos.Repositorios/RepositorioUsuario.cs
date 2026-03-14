using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioUsuario : RepositorioBase
    {
        public RepositorioUsuario()
        {
        }

        public List<Usuario> Consultar(string LoginUsuario)
        {
            var reader = conexion.EjecutarConsultaSql("SELECT u.*,t.Siglas,ca.NombreTipoCargo " +
                "FROM Usuario u INNER JOIN TipoIdentificacion t ON u.IdTipoIdentificacion = t.IdTipoIdentificacion " +
                "INNER JOIN Cargo ca ON u.IdCargo = ca.IdCargo;");

            List<Usuario> listaUsuario = new List<Usuario>();

            while (reader.Read())
            {
                Usuario Usuario = new Usuario(reader);
                listaUsuario.Add(Usuario);
            }

            reader.Close();

            return listaUsuario;
        }

        public Usuario Obtener(string login)
        {
            Usuario usuario = null;

            var reader = conexion.EjecutarConsultaSql("SELECT u.*,t.Siglas,ca.NombreTipoCargo " +
                "FROM Usuario u INNER JOIN TipoIdentificacion t ON u.IdTipoIdentificacion = t.IdTipoIdentificacion " +
                $"INNER JOIN Cargo ca ON u.IdCargo = ca.IdCargo WHERE u.NombreUsuario = '{login}';");

            while (reader.Read())
            {
                usuario = new Usuario(reader);                
            }

            reader.Close();

            return usuario;
        }

        public int Insertar(Usuario registro)
        {
            return conexion.EjecutarComandoSql($"INSERT INTO Usuario (IdTipoIdentificacion,IdCargo,NombreUsuario,ContraseñaUsuario,TelefonoUsuario,FechaNacimientoUsuario,Habilitado,NombreCompleto,CorreoElectronico,NumeroIdentificacion) Values({registro.TipoIdentificacion.IdTipoIdentificacion},{registro.Cargo.IdCargo},'{registro.NombreUsuario}','{registro.ContraseñaUsuario}','{registro.TelefonoUsuario}','{registro.FechaNacimientoUsuario.ToString("yyyy/MM/dd")}','{registro.Habilitado}','{registro.NombreCompleto}','{registro.CorreoElectronico}','{registro.NumeroIdentificacion}')");
        }

        public int Modificar(Usuario registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE Usuario SET IdTipoIdentificacion={registro.TipoIdentificacion.IdTipoIdentificacion},IdCargo={registro.Cargo.IdCargo},NombreUsuario='{registro.NombreUsuario}',ContraseñaUsuario='{registro.ContraseñaUsuario}',TelefonoUsuario='{registro.TelefonoUsuario}',FechaNacimientoUsuario='{registro.FechaNacimientoUsuario.ToString("yyyy/MM/dd")}',Habilitado='{registro.Habilitado}',NombreCompleto='{registro.NombreCompleto}',CorreoElectronico='{registro.CorreoElectronico}',NumeroIdentificacion='{registro.NumeroIdentificacion}' WHERE  IdUsuario={registro.IdUsuario} ");
        }

        public int Eliminar(Usuario registro)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM Usuario WHERE IdUsuario = {registro.IdUsuario}");
        }
    }
}
