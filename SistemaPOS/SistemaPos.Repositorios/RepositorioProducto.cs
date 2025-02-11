using Microsoft.IdentityModel.Tokens;
using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioProducto : RepositorioBase
    {
        public List<Producto> Consultar(string NombreProducto, string CodigoBarrasProducto, int validacionProducto)
        {
            string strconsulta = ($"SELECT IdProducto,NombreProducto, CodigoBarrasProducto,PrecioProducto,CantidadDisponibleProducto,IvaProducto,PorcentajeGanancia FROM Producto WHERE NombreProducto LIKE '%{NombreProducto}%'");

            if (!CodigoBarrasProducto.IsNullOrEmpty())
            {
                strconsulta += $"AND CodigoBarrasProducto = '{CodigoBarrasProducto}'";
            }
            if (validacionProducto > 0)
            {
                strconsulta += $" AND CantidadDisponibleProducto >= {validacionProducto}";
            }
            var reader = conexion.EjecutarConsultaSql(strconsulta);

            List<Producto> listaProducto = new List<Producto>();

            while (reader.Read())
            {
                Producto Producto = new Producto(reader);
                listaProducto.Add(Producto);
            }

            reader.Close();

            return listaProducto;

        }

        public int Insertar(Producto registro)
        {
            return conexion.EjecutarComandoSql($"INSERT INTO Producto (NombreProducto,CodigoBarrasProducto,PrecioProducto,CantidadDisponibleProducto,IvaProducto,PorcentajeGanancia) Values('{registro.NombreProducto}','{registro.CodigoBarrasProducto}',{registro.PrecioProducto},{registro.CantidadDisponibleProducto},{registro.IvaProducto},{registro.PorcentajeGanancia})");
        }

        public int Modificar(Producto registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE Producto SET NombreProducto='{registro.NombreProducto}',CodigoBarrasProducto='{registro.CodigoBarrasProducto}',PrecioProducto={registro.PrecioProducto},CantidadDisponibleProducto={registro.CantidadDisponibleProducto},IvaProducto={registro.IvaProducto},PorcentajeGanancia={registro.PorcentajeGanancia} WHERE IdProducto ={registro.IdProducto}");
        }
        public int modificarCantidad(DetalleVentas registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE Producto SET CantidadDisponibleProducto = CantidadDisponibleProducto - {registro.CantidadProducto} WHERE IdProducto ={registro.Producto.IdProducto}");
        }
        public int Eliminar(Producto registro)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM Producto WHERE  IdProducto= {registro.IdProducto}");
        }
    }
}
