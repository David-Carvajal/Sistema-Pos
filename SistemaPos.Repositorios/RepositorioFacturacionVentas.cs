using Microsoft.Data.SqlClient;
using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioFacturacionVentas : RepositorioBase
    {
        public RepositorioFacturacionVentas()
        {
        }

        public List<FacturacionVentas> Consultar(string NombreCliente, int IdFormasPago, int IdUsuario, DateTime? FechaInicio, DateTime? FechaFin)
        {
            string strConsulta = "select Fv.* , c.NombreCliente,Fp.NombreMetodoPago , u.NombreUsuario from FacturacionVentas Fv INNER JOIN Cliente c on c.IdCliente = Fv.IdCliente INNER JOIN Usuario u on u.IdUsuario = Fv.IdUsuario INNER JOIN FormasPago Fp on Fp.IdFormaPago = Fv.IdFormaPago" +
            $" WHERE c.NombreCliente LIKE '%{NombreCliente}%'";

            if (IdFormasPago != -100)
                strConsulta += $" AND Fv.IdFormaPago = {IdFormasPago}";
            
            if (IdUsuario != -100)
                strConsulta += $" AND Fv.IdUsuario = {IdUsuario}";

            if (FechaInicio.HasValue)
                strConsulta += $" AND Fv.FechaHoraVenta >= '{FechaInicio.Value.ToString("yyyy/MM/dd")}'";

            if (FechaFin.HasValue)
                strConsulta += $"AND Fv.FechaHoraVenta  < '{FechaFin.Value.AddDays(1).ToString("yyyy/MM/dd")}'";
            
            strConsulta += "ORDER BY Fv.IdEncabezadoVentas DESC";

            var reader = conexion.EjecutarConsultaSql(strConsulta);

            List<FacturacionVentas> listaFacturacionVentas = new List<FacturacionVentas>();

            while (reader.Read())
            {
                FacturacionVentas FacturacionVentas = new FacturacionVentas(reader);
                listaFacturacionVentas.Add(FacturacionVentas);
            }

            reader.Close();

            return listaFacturacionVentas;
        }

        public int InsertarSP(FacturacionVentas registro) 
        {
            SqlParameter[] Parametros = new SqlParameter[]
            {
                new SqlParameter("@IdEncabezadoVentas",registro.IdEncabezadoVentas),
                new SqlParameter("@NumeroFacturacion",registro.NumeroFacturacion),
                new SqlParameter("@IdCliente",registro.Cliente.IdCliente),
                new SqlParameter("@ValorVenta",registro.ValorVenta),
                new SqlParameter("@ValorDescuento",registro.ValorDescuento),
                new SqlParameter("@ValorTotal",registro.ValorTotal),
                new SqlParameter("@IdFormaPago",registro.FormasDePago.IdFormaPago),
                new SqlParameter("@ValorCambio",registro.ValorCambio),
                new SqlParameter("@IdUsuario",registro.Usuario.IdUsuario)

            };
             var reader = conexion.EjecutarProcedimientoAlmacenado("SP_FactVentas",Parametros);

            while (reader.Read())
            {
                registro.IdEncabezadoVentas = reader.GetInt32(0);
            }

            reader.Close();

            return registro.IdEncabezadoVentas;
        }

        public int InsertarDetalleVenta(DetalleVentas registro)
        {
            return conexion.EjecutarComandoSql($"Insert into DetalleVentas(IdEncabezadoVentas,IdProducto, CantidadProductos, ValorUnitario, ValorTotal)  " +
                $"values({registro.IdFacturacionVentas},{registro.Producto.IdProducto},{registro.CantidadProducto},{registro.ValorUnitario},{registro.ValorTotal})");
        }
        public int Insertar(FacturacionVentas registro)
        {
            return conexion.EjecutarComandoSql($"Insert into FacturacionVentas(FechaHoraVenta,NumeroFacturacion, IdCliente, ValorVenta,ValorDescuento, ValorTotal,IdFormaPago,ValorCambio,IdUsuario)  values(GETDATE() ,{registro.NumeroFacturacion},{registro.Cliente.IdCliente},{registro.ValorVenta},{registro.ValorDescuento},{registro.ValorTotal},{registro.FormasDePago.IdFormaPago},{registro.ValorCambio},{registro.Usuario.IdUsuario})");

        }
        public int Modificar(FacturacionVentas registro)
        {
            return  conexion.EjecutarComandoSql($"UPDATE FacturacionVentas SET NumeroFacturacion = {registro.NumeroFacturacion}, IdCliente= {registro.Cliente.IdCliente}, ValorVenta = {registro.ValorVenta}, ValorDescuento = {registro.ValorDescuento}, ValorTotal= {registro.ValorTotal},IdFormaPago= {registro.FormasDePago.IdFormaPago},ValorCambio= {registro.ValorCambio},IdUsuario= {registro.Usuario.IdUsuario} WHERE IdEncabezadoVentas = {registro.IdEncabezadoVentas}");
            
        }
        public int Eliminar(FacturacionVentas registro)
        {
            return  conexion.EjecutarComandoSql($"DELETE FROM FacturacionVentas WHERE IdEncabezadoVentas = {registro.IdEncabezadoVentas}");
            
        }

    }
}
