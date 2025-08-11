using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace ProyectoWebReparaciones1.CapaDatos
{
    public class Conexion
    {
        public static string Cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static SqlConnection Conectar()
        {
            return new SqlConnection(Cadena);
        }
    }


}