using System;
using System.Data;
using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class AsignacionService
    {
        // *** PENDIENTES (para Asignaciones.aspx) ***
        public DataTable ObtenerPendientes()
        {
            return AsignacionesDAO.ObtenerPendientesData();
        }

        public void Asignar(int reparacionId, int tecnicoId, DateTime fecha)
        {
            var a = new AsignacionesMO
            {
                ReparacionID = reparacionId,
                TecnicoID = tecnicoId,
                FechaAsignacion = fecha
            };

            AsignacionesDAO.InsertarAsignacion(a);
            AsignacionesDAO.CambiarEstadoReparacion(reparacionId, "Asignada");
        }

        // *** USADO EN DetallesReparacion.aspx.cs ***
        public AsignacionesMO ObtenerPorReparacion(int reparacionId)
        {
            return AsignacionesDAO.ObtenerPorReparacion(reparacionId);
        }

        // *** OPCIONAL: crear asignación desde otro flujo ***
        public int Crear(AsignacionesMO a)
        {
            var id = AsignacionesDAO.InsertarAsignacion(a);
            AsignacionesDAO.CambiarEstadoReparacion(a.ReparacionID, "Asignada");
            return id;
        }
    }
}
