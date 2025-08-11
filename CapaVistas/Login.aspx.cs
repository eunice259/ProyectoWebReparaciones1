using System;
using System.Text.RegularExpressions;
using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly UsuarioService _service = new UsuarioService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["Usuario"] != null)
                Response.Redirect("~/CapaVistas/Inicio.aspx");
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            // 1) Dispara validaciones del lado del cliente/servidor (ASP.NET validators)
            Page.Validate();
            if (!Page.IsValid)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Usuario: solo letras. Contraseña: solo números.";
                return;
            }

            var u = txtUsuario.Text.Trim();
            var c = txtClave.Text.Trim();

            // 2) Validación extra del lado del servidor (por seguridad)
            var rxUsuario = new Regex("^[A-Za-zÁÉÍÓÚáéíóúÑñ]+$");
            var rxClaveNum = new Regex("^[0-9]+$");

            if (!rxUsuario.IsMatch(u))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "El usuario solo puede contener letras (sin espacios ni números).";
                return;
            }
            if (!rxClaveNum.IsMatch(c))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "La contraseña solo puede contener números.";
                return;
            }

            // 3) Autenticación
            UsuariosMO usr = _service.Login(u, c);
            if (usr == null)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            // Guarda datos mínimos en sesión
            Session["Usuario"] = usr.Usuario;
            Session["Nombre"] = usr.Nombre;
            Session["Rol"] = usr.Rol;
            Session["UsuarioID"] = usr.UsuarioID;

            Response.Redirect("~/CapaVistas/Inicio.aspx");
        }
    }
}

