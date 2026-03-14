using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioDetalleVentas : RepositorioBase
    {
        public RepositorioDetalleVentas()
        {
        }

        public List<DetalleVentas> Consultar()
        {
            var reader = conexion.EjecutarConsultaSql("SELECT IdDetalleVenta, IdEncabezadoVentas, IdProducto, CantidadProductos, ValorUnitario, ValorTotal FROM DetalleVentas;");

            List<DetalleVentas> listaDetalleVentas = new List<DetalleVentas>();

            while (reader.Read())
            {
                DetalleVentas DetalleVentas = new DetalleVentas(reader);
                listaDetalleVentas.Add(DetalleVentas);
            }

            reader.Close();

            return listaDetalleVentas;
        }

       


        public int Insertar(DetalleVentas registro)
        {
            return conexion.EjecutarComandoSql($"Insert into DetalleVentas(IdEncabezadoVentas,IdProducto, CantidadProductos, ValorUnitario, ValorTotal)  " +
                $"values({registro.IdFacturacionVentas},{registro.Producto.IdProducto},{registro.CantidadProducto},{registro.ValorUnitario},{registro.ValorTotal})");
        }
        public int Modificar(DetalleVentas registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE DetalleVentas SET CantidadProductos = {registro.CantidadProducto}, ValorUnitario = {registro.ValorUnitario}, ValorTotal= {registro.ValorTotal} WHERE IdDetalleVenta = {registro.IdDetalleVenta}");
            
        }
        public int Eliminar(DetalleVentas registro)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM DetalleVentas WHERE IdDetalleVenta = {registro.IdDetalleVenta}");
            
        }
    }
}
