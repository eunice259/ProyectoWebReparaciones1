using System.Collections.Generic;
using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class ReparacionService
    {
        public void Crear(ReparacionesMO r) => ReparacionesDAO.InsertarReparacion(r);
        public List<ReparacionesMO> ObtenerTodos() => ReparacionesDAO.ObtenerReparaciones();
        public void Actualizar(ReparacionesMO r) => ReparacionesDAO.ActualizarReparacion(r);
        public void Eliminar(int id) => ReparacionesDAO.EliminarReparacion(id);

        // TODO: Cambiar estado a "Asignada" desde módulo Asignaciones
        // TODO: Cambiar estado a "Finalizada" desde DetallesReparacion

        public void MarcarComoAsignada(int reparacionId)
        {
            ReparacionesDAO.ActualizarEstado(reparacionId, "Asignada");
        }

        public void MarcarComoFinalizada(int reparacionId)
        {
            ReparacionesDAO.ActualizarEstado(reparacionId, "Finalizada");
        }

    }
}
