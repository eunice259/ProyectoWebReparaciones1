using ProyectoWebReparaciones1.CapaDatos;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaLogica
{
    public class UsuarioService
    {
        public UsuariosMO Login(string usuario, string clave)
        {
            return UsuariosDAO.Validar(usuario, clave);
        }
    }
}
