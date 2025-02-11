using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasPos.Pruebas
{
    internal class UnitTestFormasPago
    {
        [Test]
        public void InsertarFormasPago() 
        {
           
            FormasPago registro = new FormasPago();
            
            registro.NombreMetodoPago = "Tarjeta Credito";

            RepositorioFormasPago objrepoFormasPago = new RepositorioFormasPago();
            int resultado = objrepoFormasPago.Insertar(registro);
            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");
        }
        [Test]
        public void ModificarFormasPago() 
        {

            FormasPago registro = new FormasPago();
            registro.IdFormaPago = 4;
            registro.NombreMetodoPago = "Tarjeta Debito";

            RepositorioFormasPago objrepoFormasPago = new RepositorioFormasPago();
            int resultado = objrepoFormasPago.Modificar(registro);
            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");
        }
        [Test]
        public void EliminarFormasPago() 
        {

            FormasPago registro = new FormasPago();
            registro.IdFormaPago = 4;
            

            RepositorioFormasPago objrepoFormasPago = new RepositorioFormasPago();
            int resultado = objrepoFormasPago.Eliminar(registro);
            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");
        }
    }
}
