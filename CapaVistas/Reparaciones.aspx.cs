using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaModelo;
using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Reparaciones : Page
    {
        private readonly ReparacionService _service = new ReparacionService();
        private readonly EquipoService _eqService = new EquipoService();
        private readonly ClienteService _cliService = new ClienteService();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) { pnlNuevo.Visible = false; CargarGrilla(); CargarEquipos(); txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd"); txtEstado.Text = "Pendiente"; }
        }

        private void CargarGrilla() { gvReps.DataSource = _service.ObtenerTodos(); gvReps.DataBind(); }
        private void CargarEquipos()
        {
            var equipos = _eqService.ObtenerTodos();
            var clientes = _cliService.ObtenerTodos(); 

            
            var lista = from eq in equipos
                        join cl in clientes on eq.ClienteID equals cl.ClienteID
                        select new
                        {
                            EquipoID = eq.EquipoID,
                            Descripcion = $"[{eq.EquipoID}] - {eq.TipoEquipo} {eq.Modelo} - Cliente: {cl.Nombre}"
                        };

            ddlEquipos.DataSource = lista.ToList();
            ddlEquipos.DataTextField = "Descripcion";
            ddlEquipos.DataValueField = "EquipoID";
            ddlEquipos.DataBind();
            ddlEquipos.Items.Insert(0, new ListItem("-- Seleccione equipo --", ""));
        }


        protected void btnNuevo_Click(object s, EventArgs e) { pnlNuevo.Visible = !pnlNuevo.Visible; if (pnlNuevo.Visible) { txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd"); txtEstado.Text = "Pendiente"; } }
        protected void btnCancelar_Click(object s, EventArgs e) { pnlNuevo.Visible = false; }

        protected void btnGuardar_Click(object s, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlEquipos.SelectedValue)) { lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Seleccione equipo."; return; }
                var r = new ReparacionesMO { EquipoID = int.Parse(ddlEquipos.SelectedValue), FechaSolicitud = DateTime.Parse(txtFecha.Text), Estado = "Pendiente" };
                _service.Crear(r); pnlNuevo.Visible = false; CargarGrilla(); lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Reparación guardada (Pendiente).";
            }
            catch (Exception ex) { lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Error: " + ex.Message; }
        }

        protected void gvReps_RowEditing(object s, GridViewEditEventArgs e) { gvReps.EditIndex = e.NewEditIndex; CargarGrilla(); }
        protected void gvReps_RowCancelingEdit(object s, GridViewCancelEditEventArgs e) { gvReps.EditIndex = -1; CargarGrilla(); }
        protected void gvReps_RowUpdating(object s, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvReps.DataKeys[e.RowIndex].Value);
            GridViewRow r = gvReps.Rows[e.RowIndex];
            var rep = new ReparacionesMO
            {
                ReparacionID = id,
                EquipoID = int.Parse(((TextBox)r.Cells[1].Controls[0]).Text),
                FechaSolicitud = DateTime.Parse(((TextBox)r.Cells[2].Controls[0]).Text),
                Estado = ((TextBox)r.Cells[3].Controls[0]).Text.Trim()
            };
            _service.Actualizar(rep); gvReps.EditIndex = -1; CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Reparación actualizada.";
        }
        protected void gvReps_RowDeleting(object s, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvReps.DataKeys[e.RowIndex].Value); _service.Eliminar(id); CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Reparación eliminada.";
        }
    }
}
