using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using SistemaPos.Repositorios;

namespace SistemasPos.Pruebas
{
    public class UnitTestUsuario
    {
        [Test]
        public void InsertarUsuario()
        {
            Usuario registro = new Usuario();
            registro.TipoIdentificacion = new TipoIdentificacion();
            registro.Cargo = new Cargo();

            registro.TipoIdentificacion.IdTipoIdentificacion = 2;
            registro.Cargo.IdCargo = 2;
            registro.NombreUsuario = "Chanty";
            registro.ContraseñaUsuario = "Chanty_1211";
            registro.TelefonoUsuario = "3154821364";
            registro.FechaNacimientoUsuario = new DateTime(1991, 11, 23);
            registro.Habilitado = true;

            RepositorioUsuario objrepoUsuario = new RepositorioUsuario();
            int resultado = objrepoUsuario.Insertar(registro);

            if (resultado <= 0)
                Assert.Fail("Usuario no registrado");                            
        }

        [Test]
        public void ModificarUsuario() 
        {
            Usuario registro = new Usuario();
            registro.TipoIdentificacion = new TipoIdentificacion();
            registro.Cargo = new Cargo();

            registro.IdUsuario = 7;
            registro.TipoIdentificacion.IdTipoIdentificacion = 2;
            registro.Cargo.IdCargo = 2;
            registro.NombreUsuario = "Chantyssssssss";
            registro.ContraseñaUsuario = "Chanty_1211";
            registro.TelefonoUsuario = "3154821364";
            registro.FechaNacimientoUsuario = new DateTime(1991, 11, 23);
            registro.Habilitado = true;

            RepositorioUsuario objrepoUsuario = new RepositorioUsuario();
            int resultado = objrepoUsuario.Modificar(registro);

            if (resultado <= 0)
                Assert.Fail("Usuario no registrado");
        }
        
        [Test]
        public void EliminarUsuario() 
        {
            Usuario registro = new Usuario();
            
            registro.IdUsuario = 6;
           
            RepositorioUsuario objrepoUsuario = new RepositorioUsuario();
            int resultado = objrepoUsuario.Eliminar(registro);

            if (resultado <= 0)
                Assert.Fail("Usuario no registrado");
        }
    }
}