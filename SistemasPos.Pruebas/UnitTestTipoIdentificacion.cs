using SistemaPos.Entidades;
using SistemaPos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasPos.Pruebas
{
    internal class UnitTestTipoIdentificacion
    {
        [Test]
        public void InsertarTipoIdentificacion() 
        {
         
            TipoIdentificacion registro = new TipoIdentificacion();
            
            registro.NombreTipoIdentificacion = "Pasaporte";
            registro.Siglas = "PA";

            RepositorioTipoIdentificacion objrepoTipoIdentificacion = new RepositorioTipoIdentificacion();
            int resultado = objrepoTipoIdentificacion.Insertar(registro);

            if (resultado <= 0)
                Assert.Fail("Tipo De Identificacion no registrado");

        }
        [Test]  
        public void ModificarTipoIdentificacion()
        {

            TipoIdentificacion registro = new TipoIdentificacion();
            registro.IdTipoIdentificacion = 4;
            registro.NombreTipoIdentificacion = "Pasaporte Extranjero";
            registro.Siglas = "PA";

            RepositorioTipoIdentificacion objrepoTipoIdentificacion = new RepositorioTipoIdentificacion();
            int resultado = objrepoTipoIdentificacion.Modificar(registro);

            if (resultado <= 0)
                Assert.Fail("Tipo De Identificacion no registrado");

        }
        [Test]  
        public void EliminarTipoIdentificacion()
        {
            
            TipoIdentificacion registro = new TipoIdentificacion();
            registro.IdTipoIdentificacion = 4;
           
            RepositorioTipoIdentificacion objrepoTipoIdentificacion = new RepositorioTipoIdentificacion();
            int resultado = objrepoTipoIdentificacion.Eliminar(registro);

            if (resultado <= 0)
                Assert.Fail("Tipo De Identificacion no registrado");

        
        }
    }
}
