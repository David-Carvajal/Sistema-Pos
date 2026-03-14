using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasPos.Pruebas
{
    internal class UnitTestCargo
    {
        [Test]
        public void InsertarCargo() 
        {
            Cargo registro = new Cargo();
            
            registro.NombreTipoCargo = "Lorena";
            RepositorioCargo objrepoCargo = new RepositorioCargo();
            int resultado = objrepoCargo.Insertar(registro);

            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");

        }

        [Test]
        public void ModificarCargo()
        {
            Cargo registro = new Cargo();
            registro.IdCargo = 3;
            registro.NombreTipoCargo = "Anyeloyyyyy";
            RepositorioCargo objrepoCargo = new RepositorioCargo();
            int resultado = objrepoCargo.Modificar(registro);

            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");

        }

        [Test]
        public void EliminarCargo()
        {
            Cargo registro = new Cargo();
            registro.IdCargo = 6;
            
            RepositorioCargo objrepoCargo = new RepositorioCargo();
            int resultado = objrepoCargo.Eliminar(registro);

            if (resultado <= 0)
                Assert.Fail("Cargo no registrado");

        }
    }
}
