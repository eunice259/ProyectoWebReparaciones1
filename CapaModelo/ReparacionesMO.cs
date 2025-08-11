using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class ReparacionesMO
    {
        public int ReparacionID { get; set; }
        public int EquipoID { get; set; } // Llave foránea
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }
    }
}