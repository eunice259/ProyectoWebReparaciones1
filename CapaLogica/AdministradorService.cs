using System.Collections.Generic;
using ProyectoWebReparaciones1.CapaModelo;
using ProyectoWebReparaciones1.CapaDatos;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class AdministradorService
    {
        public static List<VistaGeneralMO> ObtenerVistaGeneral()
        {
            return AdministradorDAO.ObtenerVistaGeneral();
        }
    }
}
