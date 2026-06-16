using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControlStock.BD.Datos.Entity
{
    public class Venta
    {
        public int IdVentas { get; set; }
        public DateAndTime DateAndTime { get; set; }
        public int Total { get; set; }
    }
}
