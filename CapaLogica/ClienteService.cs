using System.Collections.Generic;
using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class ClienteService
    {
        // Crear (Insertar nuevo cliente)
        public void Crear(ClientesMO cliente)
        {
            ClientesDAO.InsertarCliente(cliente);
        }

        // Obtener todos los clientes
        public List<ClientesMO> ObtenerTodos()
        {
            return ClientesDAO.ObtenerClientes();
        }

        // Actualizar un cliente existente
        public void Actualizar(ClientesMO cliente)
        {
            ClientesDAO.ActualizarCliente(cliente);
        }

        // Eliminar un cliente por ID
        public void Eliminar(int id)
        {
            ClientesDAO.EliminarCliente(id);
        }
    }
}




