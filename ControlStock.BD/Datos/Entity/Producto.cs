using System;
using System.Collections.Generic;
using System.Text;

namespace ControlStock.BD.Datos.Entity
{
    public class Producto 
    {
        public int IdProductos { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Precio { get; set; }
        public string StockAcatual { get; set; }
        public string StockMinimo { get; set; }

    }
}
