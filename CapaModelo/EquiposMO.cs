using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class EquiposMO
    {
        public int EquipoID { get; set; }
        public string TipoEquipo { get; set; }
        public string Modelo { get; set; }
        public int ClienteID { get; set; } // Llave foránea

    }
}