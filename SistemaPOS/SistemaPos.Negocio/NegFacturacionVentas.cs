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
    public class NegFacturacionVentas
    {
        public RepositorioFacturacionVentas repositorioFacturacionVentas;
        public NegFacturacionVentas()
        {
            repositorioFacturacionVentas = new RepositorioFacturacionVentas();
        }
        public List<FacturacionVentas> Consultar(string NombreCliente, int IdFormasPago, int IdUsuario, DateTime? FechaInicio, DateTime? FechaFin)
        {

            List<FacturacionVentas> ListaFacturacionVentas = repositorioFacturacionVentas.Consultar(NombreCliente, IdFormasPago, IdUsuario, FechaInicio, FechaFin);

            return ListaFacturacionVentas;
        }

        public string Guardar(FacturacionVentas registro)
        {
            string mensaje = "";
            RepositorioFacturacionVentas repositorioFacturacionVentas = new RepositorioFacturacionVentas();
        
            if (registro.Cliente ==null) 
            {
                mensaje += " El campo cliente debe contener informacion,\n ";
            }
            if (registro.FormasDePago.IdFormaPago <= 0) 
            {
                mensaje += "El campo formas de pago debe contener informacion,\n ";
            }
            if (registro.ValorVenta == 0)
            {
                mensaje += "No se puede facturar un valor = 0 \n";
            }
            else
            {

                int resultado = repositorioFacturacionVentas.Insertar(registro);
                if (resultado > 0)
                {
                    foreach (var item in registro.DetalleVentas)
                    {
                        item.IdFacturacionVentas = resultado;
                        repositorioFacturacionVentas.InsertarDetalleVenta(item);
                    }
                    mensaje = " Se ha insertado correctamente";
                }
                else
                {
                    mensaje = "No se ha insertado correctamente";
                }
                return mensaje;

            }
            return mensaje;
        }

    }
}
