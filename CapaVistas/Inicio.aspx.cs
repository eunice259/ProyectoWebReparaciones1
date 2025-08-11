using System;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnEquipos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Equipos.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();   // Quita UsuarioID que pusiste al iniciar sesión
            Session.Abandon(); // Finaliza la sesión actual (nuevo SessionID en próxima request)
            Response.Redirect("~/CapaVistas/Login.aspx"); // Fuerza al usuario a autenticarse de nuevo
        }

    }
}


