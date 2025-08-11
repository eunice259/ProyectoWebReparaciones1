using System.Collections.Generic;
using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class DetallesReparacionService
    {
        public List<DetallesReparacionMO> ObtenerTodos() => DetallesReparacionDAO.ObtenerDetalles();

        public void Crear(DetallesReparacionMO d)
        {
            DetallesReparacionDAO.InsertarDetalle(d);

            // Al crear un detalle, marcamos la reparación como "Finalizada"
            var repSrv = new ReparacionService();
            repSrv.MarcarComoFinalizada(d.ReparacionID);
        }

        public void Actualizar(DetallesReparacionMO d) => DetallesReparacionDAO.ActualizarDetalle(d);
        public void Eliminar(int id) => DetallesReparacionDAO.EliminarDetalle(id);
    }
}
