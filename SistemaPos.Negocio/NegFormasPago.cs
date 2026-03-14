using Microsoft.IdentityModel.Tokens;
using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Negocio
{
    public class NegFormasPago
    {
        public List<FormasPago> Consultar(bool agregarItemTodas = true)
        {
            RepositorioFormasPago repositorioFormasPago = new RepositorioFormasPago();
            List<FormasPago> ListaFormasPago = repositorioFormasPago.Consultar();

            if (agregarItemTodas)
            {
                ListaFormasPago.Insert(0, new FormasPago() { IdFormaPago = -100, NombreMetodoPago = "Todas" });
            }

            return ListaFormasPago;

        }

        public string Guardar(FormasPago registro)
        {
            int resultado;
            string mensaje;
            RepositorioFormasPago repositorioFormasPago = new RepositorioFormasPago();

            if (registro.NombreMetodoPago.IsNullOrEmpty())
            {
                mensaje = "El campo Nombre metodo pago debe contener informacion";
            }
            else if (registro.NombreMetodoPago.Length > 20)
            {
                mensaje = "El nombre debe contener maximo 30 caracteres";
            }
            else
            {

                if (registro.IdFormaPago > 0)
                {
                    resultado = repositorioFormasPago.Modificar(registro);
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
                    resultado = repositorioFormasPago.Insertar(registro);
                    if (resultado == 1)
                    {
                        mensaje = "Se ha insertado correctamente";
                    }
                    else
                    {
                        mensaje = "No se ha insertado correctamente";
                    }
                }
            }
                return mensaje;
            
        }

        public string Eliminar(FormasPago registro)
        {
            RepositorioFormasPago repositorioFormasPago = new RepositorioFormasPago();
            string mensaje;
            int resultado;

            if (registro.IdFormaPago > 0)
            {
                resultado = repositorioFormasPago.Eliminar(registro);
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
                mensaje = "Debe ingresar in ID valido";
            }
            return mensaje;
        }

    }
}
