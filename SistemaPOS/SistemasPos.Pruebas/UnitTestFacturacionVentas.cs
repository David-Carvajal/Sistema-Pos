using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasPos.Pruebas
{
    internal class UnitTestFacturacionVentas
    {
        [Test]
        public void InsertaFacturacionVentas() 
        {
            FacturacionVentas registro = new FacturacionVentas();
            registro.Cliente = new Cliente();
            registro.FormasDePago = new FormasPago();
            registro.Usuario = new Usuario();

            
            registro.FechaHoraVenta = DateTime.Now;
            registro.NumeroFacturacion = 111111;
            registro.Cliente.IdCliente = 1;
            registro.ValorVenta = 10;
            registro.ValorDescuento = 19;
            registro.ValorTotal = 300;
            registro.FormasDePago.IdFormaPago = 1;
            registro.ValorCambio = 1000;
            registro.Usuario.IdUsuario = 1;

            RepositorioFacturacionVentas objrepoFacturacionVentas = new RepositorioFacturacionVentas();
            objrepoFacturacionVentas.Insertar(registro);
        }

        [Test]
        public void ModificarFacturacionVentas() 
        {
            FacturacionVentas registro = new FacturacionVentas();
            registro.Cliente = new Cliente();
            registro.FormasDePago = new FormasPago();
            registro.Usuario = new Usuario();

            registro.IdEncabezadoVentas = 4;
            registro.FechaHoraVenta = DateTime.Now;
            registro.NumeroFacturacion = 3;
            registro.Cliente.IdCliente = 1;
            registro.ValorVenta = 10222;
            registro.ValorDescuento = 19;
            registro.ValorTotal = 300;
            registro.FormasDePago.IdFormaPago = 1;
            registro.ValorCambio = 1000;
            registro.Usuario.IdUsuario = 1;

            RepositorioFacturacionVentas objrepoFacturacionVentas = new RepositorioFacturacionVentas();
            objrepoFacturacionVentas.Modificar(registro);
        }
    }
}
