using SistemaPos.Repositorios;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;

namespace SistemasPos.Negocio
{
    public class NegProducto 
    {
        public List<Producto> Consultar(string NombreProducto, string CodigoBarrasProducto, int validacionProducto) 
        {
            RepositorioProducto repositorioProducto = new RepositorioProducto();
            List<Producto> ListaProducto = repositorioProducto.Consultar(NombreProducto, CodigoBarrasProducto, validacionProducto);
            return ListaProducto;   
        }

        public string Guardar(Producto registro)
        {
            int resultado;
            string mensaje="";
            RepositorioProducto repositorioProducto = new RepositorioProducto();
            if (registro.NombreProducto.IsNullOrEmpty()) 
            {
                mensaje += "El campo nombre producto debe contener informacion,\n ";
            }
            if (registro.NombreProducto.Length >50) 
            {
                mensaje += "El nombre del producto debe contener maximo 50 caracteres, \n";
            }
            if (registro.CodigoBarrasProducto.IsNullOrEmpty()) 
            {
                mensaje += "El campo Codigo de barras debe contener informacion, \n";
            }
            if (registro.CodigoBarrasProducto.Length > 50) 
            {
                mensaje += "El Codigo de barras debe contener maximo 50 caracteres, \n";
            }
            if (registro.PrecioProducto == 0)
            {
                mensaje += "El precio del producto no puede ir vacío. \n";
            }
            if (registro.PrecioProducto > int.MaxValue || registro.PrecioProducto <= 0)
            {
                mensaje += $"El precio del producto no puede ser mayor a: {int.MaxValue} o inferior a : 0. \n";
            }
            if (registro.CantidadDisponibleProducto == 0)
            {
                mensaje += "la cantidad disponible del producto no puede ir vacío. \n";
            }
            if (registro.CantidadDisponibleProducto > int.MaxValue || registro.CantidadDisponibleProducto <= 0)
            {
                mensaje += $"la cantidad disponible del producto no puede ser mayor a {int.MaxValue} o inferior a : 0.\n";
            }
            if (registro.IvaProducto == 0)
            {
                mensaje += "El iva del producto no puede ir vacío. \n";
            }
            if (registro.IvaProducto > int.MaxValue || registro.IvaProducto <= 0)
            {
                mensaje += $"El iva del producto no puede ser superior a: {int.MaxValue} o inferior a: 0, \n";
            }
            if (registro.PorcentajeGanancia == 0)
            {
                mensaje += "EL porcentaje de ganancia no puede ir vacío. \n";
            }
            if (registro.PorcentajeGanancia > int.MaxValue || registro.PorcentajeGanancia <= 0)
            {
                mensaje += $"El porcentaje de ganancia no puede ser mayor a: {int.MaxValue} o inferior a: 0. \n";
            }
            if (mensaje.IsNullOrEmpty()) 
            {
                if (registro.IdProducto > 0)
                {
                    resultado = repositorioProducto.Modificar(registro);
                    if (resultado == 1)
                    {
                        mensaje = " El producto se ha modificado correctamente";
                    }
                    else
                    {
                        mensaje = "El producto no se ha modificado correctamente";
                    }

                }
                else
                {
                    resultado = repositorioProducto.Insertar(registro);
                    if (resultado == 1)
                    {
                        mensaje = " El producto se ha insertado correctamente";
                    }
                    else
                    {
                        mensaje = "El producto no se ha insertado correctamente";
                    }
                }
            }
            return mensaje;
        }
        public string Eliminar(Producto registro) 
        {
            int resultado;  
            string mensaje;
            RepositorioProducto repositorioProducto = new RepositorioProducto();


            if (registro.IdProducto > 0) 
            {
                resultado = repositorioProducto.Eliminar(registro);
                if (resultado == 1) 
                {
                    mensaje = "El producto se ha eliminado correctamente";
                }
                else
                {
                    mensaje = "El producto no se ha eliminado correctamente";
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
