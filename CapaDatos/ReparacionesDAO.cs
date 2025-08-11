using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class ReparacionesDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static List<ReparacionesMO> ObtenerReparaciones()
        {
            var lista = new List<ReparacionesMO>();
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"SELECT ReparacionID, EquipoID, FechaSolicitud, Estado
                               FROM Reparaciones ORDER BY ReparacionID DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ReparacionesMO
                        {
                            ReparacionID = Convert.ToInt32(dr["ReparacionID"]),
                            EquipoID = Convert.ToInt32(dr["EquipoID"]),
                            FechaSolicitud = Convert.ToDateTime(dr["FechaSolicitud"]),
                            Estado = dr["Estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public static void InsertarReparacion(ReparacionesMO r)
        {
            // Forzamos estado "Pendiente" al crear
            string estado = string.IsNullOrWhiteSpace(r.Estado) ? "Pendiente" : r.Estado;

            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado)
                               VALUES (@EquipoID, @Fecha, @Estado)";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@EquipoID", r.EquipoID);
                    cmd.Parameters.AddWithValue("@Fecha", r.FechaSolicitud);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ActualizarReparacion(ReparacionesMO r)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"UPDATE Reparaciones
                               SET EquipoID=@EquipoID, FechaSolicitud=@Fecha, Estado=@Estado
                               WHERE ReparacionID=@ID";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", r.ReparacionID);
                    cmd.Parameters.AddWithValue("@EquipoID", r.EquipoID);
                    cmd.Parameters.AddWithValue("@Fecha", r.FechaSolicitud);
                    cmd.Parameters.AddWithValue("@Estado", r.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void EliminarReparacion(int id)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = "DELETE FROM Reparaciones WHERE ReparacionID=@ID";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void ActualizarEstado(int reparacionId, string nuevoEstado)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"UPDATE Reparaciones
                       SET Estado = @Estado
                       WHERE ReparacionID = @ID";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@ID", reparacionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
