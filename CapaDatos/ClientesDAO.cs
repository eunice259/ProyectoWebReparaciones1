
using System;
using System.Collections.Generic;
using System.Configuration;             
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;


namespace ProyectoWebReparaciones1.CapaDatos
{
    public class ClientesDAO
    {
        private static string cadena = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;


        public static List<ClientesMO> ObtenerClientes()
        {
            List<ClientesMO> lista = new List<ClientesMO>();

            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string query = "SELECT * FROM Clientes";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new ClientesMO
                    {
                        ClienteID = Convert.ToInt32(dr["ClienteID"]),
                        Nombre = dr["Nombre"].ToString(),
                        CorreoElectronico = dr["CorreoElectronico"].ToString(),
                        Telefono = dr["Telefono"].ToString()
                    });
                }
            }

            return lista;
        }

        public static void InsertarCliente(ClientesMO cliente)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string query = "INSERT INTO Clientes (Nombre, CorreoElectronico, Telefono) VALUES (@Nombre, @Correo, @Telefono)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Correo", cliente.CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarCliente(ClientesMO cliente)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string query = "UPDATE Clientes SET Nombre = @Nombre, CorreoElectronico = @Correo, Telefono = @Telefono WHERE ClienteID = @ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", cliente.ClienteID);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Correo", cliente.CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarCliente(int id)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string query = "DELETE FROM Clientes WHERE ClienteID = @ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
