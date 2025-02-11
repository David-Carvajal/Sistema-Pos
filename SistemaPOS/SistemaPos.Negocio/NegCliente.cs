using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System.Text.RegularExpressions;

namespace SistemaPos.Negocio
{
    public class NegCliente
    {
        public RepositorioCliente repositorioCliente;

        public NegCliente()
        {
            repositorioCliente=new RepositorioCliente();
        }

        public List<Cliente> Consultar(string NombreCliente, string NumeroIdentificacionfiltro)
        {
           
            List<Cliente> ListaCliente = repositorioCliente.Consultar(NombreCliente, NumeroIdentificacionfiltro);
            return ListaCliente;    

        }
        public Cliente validar(string cliente)
        {
            Cliente variableCliente = repositorioCliente.ClienteGenerico(cliente);
            return variableCliente;
        }

        public string Guardar(Cliente registro)
        {
            int resultado;
            string mensaje = "";

            registro.Usuario = new Usuario();
            registro.Usuario.IdUsuario = SesionUsuario.usuarioActual.IdUsuario;




            if (registro.NombreCliente.IsNullOrEmpty())
            {
                mensaje += "El campo nombre Cliente debe contener informacion, \n";
            }
            if (registro.NombreCliente.Length > 50)
            {
                mensaje += "El nombre debe contener maximo 50 caracteres, \n";
            }
            if (registro.TipoIdentificacion.IdTipoIdentificacion < 1)
            {
                mensaje += "El campo tipo identificacion debe ser seleccionado, \n";
            }
            if (registro.NumeroIdentificacion.IsNullOrEmpty())
            {
                mensaje += "El campo debe contener informacion, \n";
            }
            if (registro.NumeroIdentificacion.Length > 20)
            {
                mensaje += "El nombre debe contener maximo 20 caracteres, \n";
            }
            if (registro.CorreoElectronico.IsNullOrEmpty())
            {
                mensaje += "El campo debe contener informacion, \n";
            }
            if (registro.CorreoElectronico.Length > 50)
            {
                mensaje += "El nombre debe contener maximo 50 caracteres, \n";
            }
            if (!Regex.IsMatch(registro.CorreoElectronico, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                mensaje += ("El correo electrónico no es válido, \n");
            }
            if (registro.TelefonoCliente.IsNullOrEmpty())
            {
                mensaje += "El campo debe contener informacion, \n";
            }
            if (registro.TelefonoCliente.Length > 20)
            {
                mensaje += "El nombre debe contener maximo 20 caracteres,  \n";
            }
            if (mensaje.IsNullOrEmpty())
            {
                if (registro.IdCliente > 0)
                {
                    resultado = repositorioCliente.Modificar(registro);
                    if (resultado == 1)
                    {
                        mensaje = "Se ha modificado correctamente";

                    }
                    else
                    {
                        mensaje = "No se ha modificado correctamente";
                    }
                }
                else
                {
                    resultado = repositorioCliente.Insertar(registro);
                    if (resultado == 1)
                    {
                        mensaje = " Se ha insertado correctamente";
                    }
                    else
                    {
                        mensaje = "No se ha insertado correctamente";
                    }
                }
            }

            return mensaje;
        }

        public string Eliminar(int Idcliente)
        {
           
            string mensaje;
            int resultado;

            if (Idcliente > 0)
            {
                resultado = repositorioCliente.Eliminar(Idcliente);
                if (resultado == 1)
                {
                    mensaje = "Se ha eliminado correctamente";
                }
                else
                {
                    mensaje = "No se ha eliminado correctamente";
                }
            }
            else
            {
                mensaje = "Debe ingresar un ID valido";
            }

            return mensaje;
        }
    }
}
