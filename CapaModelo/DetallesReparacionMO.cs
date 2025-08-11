using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class DetallesReparacionMO
    {
        public int DetalleID { get; set; }
        public int ReparacionID { get; set; } // Llave foránea
        public string Descripcion { get; set; }
        public System.DateTime? FechaInicio { get; set; }
        public System.DateTime? FechaFin { get; set; }

    }
}