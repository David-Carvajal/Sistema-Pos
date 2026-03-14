using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Negocio
{
    public class NegDetalleVentas
    {
        public List<DetalleVentas> Consultar()
        { 
            RepositorioDetalleVentas repositorioDetalleVentas = new RepositorioDetalleVentas();
            List<DetalleVentas> ListaDetalleVentas = repositorioDetalleVentas.Consultar();
            return ListaDetalleVentas;
        }

        public string Guardar(DetalleVentas registro) 
        {
            int resultado;
            string mensaje;
            RepositorioDetalleVentas repositorioDetalleVentas = new RepositorioDetalleVentas();

            if (registro.IdDetalleVenta > 0)
            {
                resultado = repositorioDetalleVentas.Modificar(registro);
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
                resultado = repositorioDetalleVentas.Insertar(registro);
                if (resultado == 1)
                {
                    mensaje = " Se ha insertado correctamente";
                }
                else
                {
                    mensaje = "No se ha insertado correctamente";
                }
            }

            return mensaje;
        }


        public string Eliminar(DetalleVentas registro) 
        {
            RepositorioDetalleVentas repositorioDetalleVentas = new RepositorioDetalleVentas();
            string mensaje;
            int resultado;

            if (registro.IdDetalleVenta > 0)
            {
                resultado = repositorioDetalleVentas.Eliminar(registro);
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
