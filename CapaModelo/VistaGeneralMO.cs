using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class VistaGeneralMO
    {
        public int ClienteID { get; set; }
        public string NombreCliente { get; set; }
        public string CorreoCliente { get; set; }

        public int? TecnicoID { get; set; }          // <- nullable
        public string NombreTecnico { get; set; }

        public int EquipoID { get; set; }
        public string TipoEquipo { get; set; }
        public string Modelo { get; set; }

        public int ReparacionID { get; set; }
        public string Estado { get; set; }
        public DateTime FechaReparacion { get; set; } 

        public string DetalleReparacion { get; set; }
        public DateTime? FechaInicio { get; set; }    // <- nullable
        public DateTime? FechaFin { get; set; }       // <- nullable
    }
}
