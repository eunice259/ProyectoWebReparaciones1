using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class TecnicosMO
    {
        public int TecnicoID { get; set; }
        public string Nombre { get; set; }
        public string Especialidad { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }
    }
}