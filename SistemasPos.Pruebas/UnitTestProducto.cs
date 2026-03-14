using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasPos.Pruebas
{
    internal class UnitTestProducto
    {
        [Test]
        public void InsertarProducto() 
        {
            Producto registro = new Producto();
           
            registro.NombreProducto = "Chocolatina";
            registro.CodigoBarrasProducto = 12355;
            registro.PrecioProducto = 56478;
            registro.CantidadDisponibleProducto = 20;
            registro.IvaProducto = 10;
            registro.PorcentajeGanancia = 15;

            RepositorioProducto objrepoProducto = new RepositorioProducto();
            int resultado =objrepoProducto.Insertar(registro);
            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");

        }
        
        [Test]
        public void ModificarProducto() 
        {
            Producto registro = new Producto();
            registro.IdProducto = 4;
            registro.NombreProducto = "Chocolatina jet";
            registro.CodigoBarrasProducto = 12355;
            registro.PrecioProducto = 56478;
            registro.CantidadDisponibleProducto = 20;
            registro.IvaProducto = 10;
            registro.PorcentajeGanancia = 15;

            RepositorioProducto objrepoProducto = new RepositorioProducto();
            int resultado = objrepoProducto.Modificar(registro);
            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");
        }

        [Test]
        public void EliminarProducto() 
        {
            Producto registro = new Producto();
            registro.IdProducto = 4;
           
            RepositorioProducto objrepoProducto = new RepositorioProducto();
            int resultado = objrepoProducto.Eliminar(registro);
            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");
        }
    }
}
