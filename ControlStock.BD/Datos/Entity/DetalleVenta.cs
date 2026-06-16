using System;
using System.Collections.Generic;
using System.Text;

namespace ControlStock.BD.Datos.Entity
{
    public class DetalleVenta
    {
        public int IdDetalleVentas { get; set; }
        public int IdVentas { get; set; }
        public int IdProductos { get; set; }
        public int Cantidad { get; set; }
        public string PrecioUnitario { get; set; }
        public string SubTotal { get; set; }
    }
}
