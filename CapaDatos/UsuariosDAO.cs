using System;
using System.Configuration;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class UsuariosDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        // Valida usuario/clave. Devuelve el usuario o null.
        public static UsuariosMO Validar(string usuario, string clave)
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 1 UsuarioID, Usuario, Clave, Nombre, Rol
                FROM Usuarios
                WHERE Usuario = @u AND Clave = @c;", con))
            {
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@c", clave);
                con.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new UsuariosMO
                        {
                            UsuarioID = Convert.ToInt32(dr["UsuarioID"]),
                            Usuario = dr["Usuario"].ToString(),
                            Clave = dr["Clave"].ToString(),
                            Nombre = dr["Nombre"].ToString(),
                            Rol = dr["Rol"].ToString()
                        };
                    }
                }
            }
            return null;
        }
    }
}
