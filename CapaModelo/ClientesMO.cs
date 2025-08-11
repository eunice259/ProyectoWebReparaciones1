using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoWebReparaciones1.CapaModelo
{
    public class ClientesMO                                    
    {
        public int ClienteID { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }

    }
}