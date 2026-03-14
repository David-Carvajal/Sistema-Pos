using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Entidades
{
    public class DetalleVentas
    {
        public int IdDetalleVenta {  get; set; }    
        public int IdFacturacionVentas{ get; set;}
        public Producto Producto { get;set; }

        public int CantidadProducto { get; set; }   
        public double ValorUnitario { get; set; }

        public double ValorTotal { get; set; }

        public string NombreProducto
        {
            get { return Producto?.NombreProducto; }
        }
        public DetalleVentas()
        {
            IdDetalleVenta = 0;
            IdFacturacionVentas = 0;
            Producto = null;
            CantidadProducto = 0;
            ValorUnitario = 0;
            ValorTotal = 0; 
        }

        public DetalleVentas(IDataReader lector)
        {
            Producto = new Producto();

            IdDetalleVenta = lector.GetInt32(0);
            IdFacturacionVentas = lector.GetInt32(1);
            Producto.IdProducto = lector.GetInt32(2);
            CantidadProducto = lector.GetInt32(3);
            ValorUnitario = lector.GetInt32(4);
            ValorTotal = lector.GetInt32(5);
            Producto.NombreProducto = lector.GetString(6);    
           
        }
    }
}
