using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaModelo;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class DetallesReparacion : Page
    {
        private readonly DetallesReparacionService _service = new DetallesReparacionService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlNuevo.Visible = false;
                CargarGrilla();
                CargarReparaciones();
            }
        }

        private void CargarGrilla()
        {
            gvDetalles.DataSource = _service.ObtenerTodos();
            gvDetalles.DataBind();
        }

        private void CargarReparaciones()
        {
            var repSrv = new ReparacionService();
            ddlReparaciones.DataSource = repSrv.ObtenerTodos();
            ddlReparaciones.DataTextField = "ReparacionID";
            ddlReparaciones.DataValueField = "ReparacionID";
            ddlReparaciones.DataBind();
            ddlReparaciones.Items.Insert(0, new ListItem("-- Seleccione una reparación --", ""));
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            pnlNuevo.Visible = !pnlNuevo.Visible;
            if (pnlNuevo.Visible) { LimpiarFormulario(); CargarReparaciones(); }
            lblMensaje.Text = "";
        }

        private void LimpiarFormulario()
        {
            hfTecnicoID.Value = ""; txtTecnico.Text = "";
            txtFechaInicio.Text = ""; txtFechaFin.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtDescripcion.Text = "";
        }

        protected void ddlReparaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlReparaciones.SelectedValue)) { LimpiarFormulario(); return; }
            int repId = int.Parse(ddlReparaciones.SelectedValue);

            var asigSrv = new AsignacionService();
            var asign = asigSrv.ObtenerPorReparacion(repId);
            if (asign != null)
            {
                txtFechaInicio.Text = asign.FechaAsignacion.ToString("yyyy-MM-dd");
                var tecSrv = new TecnicoService();
                var tec = tecSrv.ObtenerPorId(asign.TecnicoID);
                if (tec != null) { hfTecnicoID.Value = tec.TecnicoID.ToString(); txtTecnico.Text = $"{tec.TecnicoID} - {tec.Nombre}"; }
            }
            else { hfTecnicoID.Value = ""; txtTecnico.Text = "(sin técnico asignado)"; txtFechaInicio.Text = ""; }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlReparaciones.SelectedValue))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Seleccione una reparación."; return;
            }
            int repId = int.Parse(ddlReparaciones.SelectedValue);
            string prefijo = (string.IsNullOrEmpty(hfTecnicoID.Value) || string.IsNullOrEmpty(txtTecnico.Text))
                ? "Reporte de reparación: "
                : $"Técnico {hfTecnicoID.Value} - {txtTecnico.Text.Split('-')[1].Trim()} generó este reporte de reparación: ";

            var d = new DetallesReparacionMO
            {
                ReparacionID = repId,
                Descripcion = prefijo + (txtDescripcion.Text ?? "").Trim(),
                FechaInicio = string.IsNullOrEmpty(txtFechaInicio.Text) ? (DateTime?)null : DateTime.Parse(txtFechaInicio.Text),
                FechaFin = string.IsNullOrEmpty(txtFechaFin.Text) ? (DateTime?)null : DateTime.Parse(txtFechaFin.Text)
            };

            _service.Crear(d); // también marca la reparación como Finalizada
            pnlNuevo.Visible = false; CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Detalle guardado y reparación 'Finalizada'.";
        }

        protected void btnCancelar_Click(object sender, EventArgs e) { pnlNuevo.Visible = false; }

        protected void gvDetalles_RowEditing(object sender, GridViewEditEventArgs e) { gvDetalles.EditIndex = e.NewEditIndex; CargarGrilla(); }
        protected void gvDetalles_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e) { gvDetalles.EditIndex = -1; CargarGrilla(); }
        protected void gvDetalles_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvDetalles.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvDetalles.Rows[e.RowIndex];
            var d = new DetallesReparacionMO
            {
                DetalleID = id,
                ReparacionID = int.Parse(((TextBox)row.Cells[1].Controls[0]).Text.Trim()),
                Descripcion = ((TextBox)row.Cells[2].Controls[0]).Text.Trim(),
                FechaInicio = DateTime.Parse(((TextBox)row.Cells[3].Controls[0]).Text.Trim()),
                FechaFin = DateTime.Parse(((TextBox)row.Cells[4].Controls[0]).Text.Trim())
            };
            _service.Actualizar(d); gvDetalles.EditIndex = -1; CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Detalle actualizado.";
        }
        protected void gvDetalles_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvDetalles.DataKeys[e.RowIndex].Value);
            _service.Eliminar(id); CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Detalle eliminado.";
        }
    }
}
