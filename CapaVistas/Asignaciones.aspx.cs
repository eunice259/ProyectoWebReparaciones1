using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaDatos;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Asignaciones : Page
    {
        private readonly AsignacionService _service = new AsignacionService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) CargarPendientes();
        }

        private void CargarPendientes()
        {
            gvPendientes.DataSource = _service.ObtenerPendientes(); // DataTable
            gvPendientes.DataBind();
            lblMsg.Text = "";
        }

        protected void gvPendientes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            var ddl = (DropDownList)e.Row.FindControl("ddlTecnico");
            ddl.DataSource = TecnicosDAO.ObtenerTecnicos(); // List<TecnicosMO>
            ddl.DataTextField = "Nombre"; ddl.DataValueField = "TecnicoID";
            ddl.DataBind(); ddl.Items.Insert(0, new ListItem("-- Seleccione --", ""));

            var txt = (TextBox)e.Row.FindControl("txtFecha");
            txt.Text = DateTime.Today.ToString("yyyy-MM-dd");
        }

        protected void gvPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Asignar") return;

            int idx = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvPendientes.Rows[idx];

            int reparacionId = Convert.ToInt32(gvPendientes.DataKeys[idx].Value);
            var ddl = (DropDownList)row.FindControl("ddlTecnico");
            var txt = (TextBox)row.FindControl("txtFecha");

            if (string.IsNullOrEmpty(ddl.SelectedValue)) { lblMsg.ForeColor = System.Drawing.Color.Red; lblMsg.Text = "Seleccione un técnico."; return; }
            if (string.IsNullOrEmpty(txt.Text)) { lblMsg.ForeColor = System.Drawing.Color.Red; lblMsg.Text = "Seleccione la fecha."; return; }

            _service.Asignar(reparacionId, int.Parse(ddl.SelectedValue), DateTime.Parse(txt.Text));
            lblMsg.ForeColor = System.Drawing.Color.Green; lblMsg.Text = $"Reparación {reparacionId} asignada.";
            CargarPendientes();
        }

        protected void btnRefrescar_Click(object sender, EventArgs e) => CargarPendientes();
    }
}
