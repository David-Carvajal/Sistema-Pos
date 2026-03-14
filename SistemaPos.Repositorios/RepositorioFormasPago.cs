using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioFormasPago : RepositorioBase
    {
        public RepositorioFormasPago()
        {
        }

        public List<FormasPago> Consultar()
        {
            var reader = conexion.EjecutarConsultaSql("SELECT IdFormaPago, NombreMetodoPago FROM FormasPago;");

            List<FormasPago> listaFormasPago = new List<FormasPago>();

            while (reader.Read())
            {
                FormasPago FormasPago = new FormasPago(reader);
                listaFormasPago.Add(FormasPago);
            }

            reader.Close();

            return listaFormasPago;
        }
        public int Insertar(FormasPago registro)
        {
            return conexion.EjecutarComandoSql($"INSERT INTO FormasPago (NombreMetodoPago) Values('{registro.NombreMetodoPago}')");
        }

        public int Modificar(FormasPago registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE FormasPago SET NombreMetodoPago ='{registro.NombreMetodoPago}' WHERE IdFormaPago = {registro.IdFormaPago}");
        }

        public int Eliminar(FormasPago registro)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM FormasPago WHERE IdFormaPago = {registro.IdFormaPago}");
        }
    
    }  
}
