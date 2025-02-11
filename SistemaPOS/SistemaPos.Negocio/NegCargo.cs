using Microsoft.IdentityModel.Tokens;
using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System.Data.SqlTypes;


namespace SistemasPos.Negocio

{
    public class NegCargo
    {
        public List<Cargo> Consultar()
        {

            RepositorioCargo repositorioCargo = new RepositorioCargo();


            List<Cargo> ListaCargo = repositorioCargo.Consultar();

            return ListaCargo;


        }
        public string Guardar(Cargo registro)
        {
            int resultado;
            string mensaje;
            RepositorioCargo repositorioCargo = new RepositorioCargo();

            if (registro.NombreTipoCargo.IsNullOrEmpty())
            {
                mensaje = "El campo Nombre debe contener informacion";
            }
            else if (registro.NombreTipoCargo.Length > 30)
            {
                mensaje = "El nombre debe contener maximo 30 caracteres";
            }
            else
            {
                if (registro.IdCargo > 0)
                {
                    resultado = repositorioCargo.Modificar(registro);
                    if (resultado == 1)
                    {
                        mensaje = " Se ha modificado correctamente";
                    }
                    else
                    {
                        mensaje = "No se ha modificado correctamente";
                    }
                }
                else
                {
                    resultado = repositorioCargo.Insertar(registro);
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


        public string Eliminar(Cargo registro)
        {
            RepositorioCargo repositorioCargo = new RepositorioCargo();
            string mensaje;
            int resultado;

            if (registro.IdCargo > 0)
            {
                resultado = repositorioCargo.Eliminar(registro);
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
