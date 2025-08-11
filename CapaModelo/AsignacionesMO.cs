using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class AsignacionesMO
    {
        public int AsignacionID { get; set; }
        public int ReparacionID { get; set; }
        public int TecnicoID { get; set; }
        public System.DateTime FechaAsignacion { get; set; }
        public string Estado { get; set; }
    }
}
