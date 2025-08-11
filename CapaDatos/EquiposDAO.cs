using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class EquiposDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static List<EquiposMO> ObtenerEquipos()
        {
            var lista = new List<EquiposMO>();
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string query = "SELECT * FROM Equipos";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new EquiposMO
                    {
                        EquipoID = Convert.ToInt32(dr["EquipoID"]),
                        TipoEquipo = dr["TipoEquipo"].ToString(),
                        Modelo = dr["Modelo"].ToString(),
                        ClienteID = Convert.ToInt32(dr["ClienteID"])
                    });
                }
            }
            return lista;
        }

        public static void InsertarEquipo(EquiposMO equipo)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"INSERT INTO Equipos (TipoEquipo, Modelo, ClienteID)
                               VALUES (@Tipo, @Modelo, @ClienteID)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Tipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@ClienteID", equipo.ClienteID);
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarEquipo(EquiposMO equipo)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"UPDATE Equipos
                               SET TipoEquipo = @Tipo, Modelo = @Modelo, ClienteID = @ClienteID
                               WHERE EquipoID = @ID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ID", equipo.EquipoID);
                cmd.Parameters.AddWithValue("@Tipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@ClienteID", equipo.ClienteID);
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarEquipo(int id)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = "DELETE FROM Equipos WHERE EquipoID = @ID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
