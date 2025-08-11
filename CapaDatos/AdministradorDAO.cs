using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class AdministradorDAO
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static List<VistaGeneralMO> ObtenerVistaGeneral()
        {
            var lista = new List<VistaGeneralMO>();

            using (var con = new SqlConnection(cadena))
            {
                con.Open();

                // Partimos de Reparaciones (siempre habrá Equipo y Cliente relacionados)
                string sql = @"
SELECT
    c.ClienteID,
    c.Nombre             AS NombreCliente,
    c.CorreoElectronico  AS CorreoCliente,

    t.TecnicoID,
    t.Nombre             AS NombreTecnico,

    e.EquipoID,
    e.TipoEquipo,
    e.Modelo,

    r.ReparacionID,
    r.Estado,
    r.FechaSolicitud     AS FechaReparacion,

    d.Descripcion        AS DetalleReparacion,
    d.FechaInicio,
    d.FechaFin
FROM Reparaciones r
INNER JOIN Equipos e           ON r.EquipoID     = e.EquipoID
INNER JOIN Clientes c          ON e.ClienteID    = c.ClienteID
LEFT  JOIN Asignaciones a      ON r.ReparacionID = a.ReparacionID
LEFT  JOIN Tecnicos t          ON a.TecnicoID    = t.TecnicoID
LEFT  JOIN DetallesReparacion d ON r.ReparacionID = d.ReparacionID
ORDER BY r.ReparacionID DESC;";

                using (var cmd = new SqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new VistaGeneralMO
                        {
                            ClienteID = GetInt(dr, "ClienteID"),
                            NombreCliente = GetString(dr, "NombreCliente"),
                            CorreoCliente = GetString(dr, "CorreoCliente"),

                            TecnicoID = GetIntNullable(dr, "TecnicoID"),
                            NombreTecnico = GetString(dr, "NombreTecnico"),

                            EquipoID = GetInt(dr, "EquipoID"),
                            TipoEquipo = GetString(dr, "TipoEquipo"),
                            Modelo = GetString(dr, "Modelo"),

                            ReparacionID = GetInt(dr, "ReparacionID"),
                            Estado = GetString(dr, "Estado"),
                            FechaReparacion = GetDate(dr, "FechaReparacion"),

                            DetalleReparacion = GetString(dr, "DetalleReparacion"),
                            FechaInicio = GetDateNullable(dr, "FechaInicio"),
                            FechaFin = GetDateNullable(dr, "FechaFin")
                        });
                    }
                }
            }

            return lista;
        }

        // ---------- Helpers seguros ----------
        private static int GetInt(SqlDataReader dr, string col) =>
            dr[col] == DBNull.Value ? 0 : Convert.ToInt32(dr[col]);

        private static int? GetIntNullable(SqlDataReader dr, string col) =>
            dr[col] == DBNull.Value ? (int?)null : Convert.ToInt32(dr[col]);

        private static string GetString(SqlDataReader dr, string col) =>
            dr[col] == DBNull.Value ? "" : dr[col].ToString();

        private static DateTime GetDate(SqlDataReader dr, string col) =>
            dr[col] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr[col]);

        private static DateTime? GetDateNullable(SqlDataReader dr, string col) =>
            dr[col] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr[col]);
    }
}
