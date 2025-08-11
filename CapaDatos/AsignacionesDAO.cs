using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class AsignacionesDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        // PENDIENTES (para la tabla de Asignaciones)
        public static DataTable ObtenerPendientesData()
        {
            using (var con = new SqlConnection(cadena))
            using (var da = new SqlDataAdapter(@"
                SELECT 
                    r.ReparacionID,
                    c.Nombre      AS Cliente,
                    e.TipoEquipo,
                    e.Modelo,
                    r.FechaSolicitud,
                    r.Estado
                FROM Reparaciones r
                INNER JOIN Equipos  e ON r.EquipoID = e.EquipoID
                INNER JOIN Clientes c ON e.ClienteID = c.ClienteID
                LEFT  JOIN Asignaciones a ON r.ReparacionID = a.ReparacionID
                WHERE a.AsignacionID IS NULL
                  AND r.Estado = 'Pendiente'
                ORDER BY r.ReparacionID DESC;", con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // INSERTAR ASIGNACIÓN
        public static int InsertarAsignacion(AsignacionesMO a)
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(@"
                INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion)
                VALUES (@Rep, @Tec, @Fecha);
                SELECT CAST(SCOPE_IDENTITY() AS INT);", con))
            {
                cmd.Parameters.AddWithValue("@Rep", a.ReparacionID);
                cmd.Parameters.AddWithValue("@Tec", a.TecnicoID);
                cmd.Parameters.AddWithValue("@Fecha", a.FechaAsignacion);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // CAMBIAR ESTADO DE REPARACIÓN
        public static void CambiarEstadoReparacion(int reparacionId, string estado)
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(
                "UPDATE Reparaciones SET Estado=@Est WHERE ReparacionID=@Id;", con))
            {
                cmd.Parameters.AddWithValue("@Est", estado);
                cmd.Parameters.AddWithValue("@Id", reparacionId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // OBTENER LA ASIGNACIÓN (más reciente) POR REPARACIÓN
        public static AsignacionesMO ObtenerPorReparacion(int reparacionId)
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 1 AsignacionID, ReparacionID, TecnicoID, FechaAsignacion
                FROM Asignaciones
                WHERE ReparacionID = @Rep
                ORDER BY AsignacionID DESC;", con))
            {
                cmd.Parameters.AddWithValue("@Rep", reparacionId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new AsignacionesMO
                        {
                            AsignacionID = Convert.ToInt32(dr["AsignacionID"]),
                            ReparacionID = Convert.ToInt32(dr["ReparacionID"]),
                            TecnicoID = Convert.ToInt32(dr["TecnicoID"]),
                            FechaAsignacion = Convert.ToDateTime(dr["FechaAsignacion"])
                        };
                    }
                }
            }
            return null;
        }
    }
}
