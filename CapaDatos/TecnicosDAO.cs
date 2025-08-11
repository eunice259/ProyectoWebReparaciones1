using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class TecnicosDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static List<TecnicosMO> ObtenerTecnicos()
        {
            var lista = new List<TecnicosMO>();
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"SELECT TecnicoID, Nombre, Especialidad, CorreoElectronico, Telefono
                               FROM Tecnicos";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new TecnicosMO
                        {
                            TecnicoID = Convert.ToInt32(dr["TecnicoID"]),
                            Nombre = dr["Nombre"].ToString(),
                            Especialidad = dr["Especialidad"].ToString(),
                            CorreoElectronico = dr["CorreoElectronico"].ToString(),
                            Telefono = dr["Telefono"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public static void InsertarTecnico(TecnicosMO t)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"INSERT INTO Tecnicos (Nombre, Especialidad, CorreoElectronico, Telefono)
                               VALUES (@Nombre, @Especialidad, @Correo, @Telefono)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", t.Nombre);
                    cmd.Parameters.AddWithValue("@Especialidad", (object)t.Especialidad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Correo", (object)t.CorreoElectronico ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)t.Telefono ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ActualizarTecnico(TecnicosMO t)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"UPDATE Tecnicos
                               SET Nombre=@Nombre, Especialidad=@Especialidad, CorreoElectronico=@Correo, Telefono=@Telefono
                               WHERE TecnicoID=@ID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", t.TecnicoID);
                    cmd.Parameters.AddWithValue("@Nombre", t.Nombre);
                    cmd.Parameters.AddWithValue("@Especialidad", (object)t.Especialidad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Correo", (object)t.CorreoElectronico ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)t.Telefono ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void EliminarTecnico(int id)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = "DELETE FROM Tecnicos WHERE TecnicoID=@ID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // 
        public static TecnicosMO ObtenerTecnicoPorId(int id)
        {
            using (var con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"SELECT TecnicoID, Nombre, Especialidad, CorreoElectronico, Telefono
                       FROM Tecnicos WHERE TecnicoID=@ID";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new TecnicosMO
                            {
                                TecnicoID = Convert.ToInt32(dr["TecnicoID"]),
                                Nombre = dr["Nombre"].ToString(),
                                Especialidad = dr["Especialidad"].ToString(),
                                CorreoElectronico = dr["CorreoElectronico"].ToString(),
                                Telefono = dr["Telefono"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

    }
}
