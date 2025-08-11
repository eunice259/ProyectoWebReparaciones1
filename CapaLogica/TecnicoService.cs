using System.Collections.Generic;
using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class TecnicoService
    {
        // LISTAR
        public List<TecnicosMO> ObtenerTodos()
        {
            return TecnicosDAO.ObtenerTecnicos();
        }

        // OBTENER POR ID
        public TecnicosMO ObtenerPorId(int id)
        {
            return TecnicosDAO.ObtenerTecnicoPorId(id);
        }

        // CREAR
        public void Crear(TecnicosMO tecnico)
        {
            TecnicosDAO.InsertarTecnico(tecnico);
        }

        // ACTUALIZAR
        public void Actualizar(TecnicosMO tecnico)
        {
            TecnicosDAO.ActualizarTecnico(tecnico);
        }

        // ELIMINAR
        public void Eliminar(int id)
        {
            TecnicosDAO.EliminarTecnico(id);
        }
    }
}
