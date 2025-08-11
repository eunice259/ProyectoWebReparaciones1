using System;
using ProyectoWebReparaciones1.CapaLogica;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Administrador : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) Cargar(); }

        private void Cargar()    /// carga de datos en la pagina de administrador, DESDE LA CAPA LOGICA Y SE MUESTRA EN LA GRILLA
        {
            try
            {
                var data = AdministradorService.ObtenerVistaGeneral();
                gvVistaGeneral.DataSource = data; gvVistaGeneral.DataBind();     //la grilla es el GridView (la tabla con datos), Se alimenta con un DataSource (lista, DataTable, etc.) y se actualiza llamando a DataBind() que dibuja la tabla.
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = data.Count == 0 ? "Sin datos." : $"Registros: {data.Count}";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Error: " + ex.Message;  //ex es la variable para capturar el error      
            }
        }
        protected void btnRefrescar_Click(object sender, EventArgs e) => Cargar();    //VUELVE A LLAMAR AL METODO CARGAR PARA ACTUALIZAR LA GRILLA

    }
}
