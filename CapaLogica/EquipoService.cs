using System.Collections.Generic;
using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class EquipoService
    {
        public void Crear(EquiposMO equipo) => EquiposDAO.InsertarEquipo(equipo);
        public List<EquiposMO> ObtenerTodos() => EquiposDAO.ObtenerEquipos();
        public void Actualizar(EquiposMO equipo) => EquiposDAO.ActualizarEquipo(equipo);
        public void Eliminar(int id) => EquiposDAO.EliminarEquipo(id);
    }
}
