using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasPos.Pruebas
{
    internal class UnitTestDetalleVentas
    {
        [Test]
        public void InsertarDetalleVentas() 
        {
            DetalleVentas registro = new DetalleVentas();
            registro.FacturacionVentas = new FacturacionVentas();
            registro.Producto = new Producto();


            registro.FacturacionVentas.IdEncabezadoVentas = 2;
            registro.Producto.IdProducto = 2;
            registro.CantidadProducto = 10;
            registro.ValorUnitario = 4564465;
            registro.ValorTotal = 3154821364;


            RepositorioDetalleVentas objrepoDetalleVentas = new RepositorioDetalleVentas();
            objrepoDetalleVentas.Insertar(registro);
        }

        [Test]
        public void ModificarDetalleVentas() 
        {
            DetalleVentas registro = new DetalleVentas();
            registro.FacturacionVentas = new FacturacionVentas();
            registro.Producto = new Producto();

            registro.IdDetalleVenta = 15;
            registro.FacturacionVentas.IdEncabezadoVentas = 2;
            registro.Producto.IdProducto = 2;
            registro.CantidadProducto = 10;
            registro.ValorUnitario = 4564465;
            registro.ValorTotal = 3154821364;


            RepositorioDetalleVentas objrepoDetalleVentas = new RepositorioDetalleVentas();
            objrepoDetalleVentas.Modificar(registro);
        }

        [Test]
        public void EliminarDetalleVentas() 
        {
            DetalleVentas registro = new DetalleVentas();
            
            registro.IdDetalleVenta = 15;
            
            RepositorioDetalleVentas objrepoDetalleVentas = new RepositorioDetalleVentas();
            objrepoDetalleVentas.Eliminar(registro);
        }
    }
}
