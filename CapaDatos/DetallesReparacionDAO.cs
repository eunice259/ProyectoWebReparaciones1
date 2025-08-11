using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class DetallesReparacionDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static List<DetallesReparacionMO> ObtenerDetalles()
        {
            var lista = new List<DetallesReparacionMO>();
            using (var con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"SELECT DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin
                               FROM DetallesReparacion ORDER BY DetalleID DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DetallesReparacionMO
                        {
                            DetalleID = Convert.ToInt32(dr["DetalleID"]),
                            ReparacionID = Convert.ToInt32(dr["ReparacionID"]),
                            Descripcion = dr["Descripcion"].ToString(),
                            FechaInicio = dr["FechaInicio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaInicio"]),
                            FechaFin = dr["FechaFin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaFin"])
                        });
                    }
                }
            }
            return lista;
        }

        public static void InsertarDetalle(DetallesReparacionMO d)
        {
            using (var con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin)
                               VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin)";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ReparacionID", d.ReparacionID);
                    cmd.Parameters.AddWithValue("@Descripcion", d.Descripcion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaInicio", (object)d.FechaInicio ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", (object)d.FechaFin ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ActualizarDetalle(DetallesReparacionMO d)
        {
            using (var con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = @"UPDATE DetallesReparacion
                               SET ReparacionID=@ReparacionID, Descripcion=@Descripcion, 
                                   FechaInicio=@FechaInicio, FechaFin=@FechaFin
                               WHERE DetalleID=@ID";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", d.DetalleID);
                    cmd.Parameters.AddWithValue("@ReparacionID", d.ReparacionID);
                    cmd.Parameters.AddWithValue("@Descripcion", d.Descripcion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaInicio", (object)d.FechaInicio ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", (object)d.FechaFin ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void EliminarDetalle(int id)
        {
            using (var con = new SqlConnection(cadena))
            {
                con.Open();
                string sql = "DELETE FROM DetallesReparacion WHERE DetalleID=@ID";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
