using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaModelo;
using System.Text.RegularExpressions;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Equipos : Page
    {
        private readonly EquipoService _service = new EquipoService();
        private readonly ClienteService _cliService = new ClienteService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) { pnlNuevo.Visible = false; CargarGrilla(); CargarClientes(); }
        }

        private void CargarGrilla()
        {
            gvEquipos.DataSource = _service.ObtenerTodos();
            gvEquipos.DataBind();
        }

        private void CargarClientes()
        {
            ddlClientes.DataSource = _cliService.ObtenerTodos();
            ddlClientes.DataTextField = "Nombre";
            ddlClientes.DataValueField = "ClienteID";
            ddlClientes.DataBind();
            ddlClientes.Items.Insert(0, new ListItem("-- Seleccione cliente --", ""));
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            pnlNuevo.Visible = !pnlNuevo.Visible;
            if (pnlNuevo.Visible) { txtTipo.Text = txtModelo.Text = ""; CargarClientes(); }
        }

        protected void btnCancelar_Click(object sender, EventArgs e) { pnlNuevo.Visible = false; }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlClientes.SelectedValue))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "Seleccione un cliente.";
                    return;
                }

                // Validar tipo de equipo
                if (string.IsNullOrWhiteSpace(txtTipo.Text.Trim()))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El tipo de equipo es obligatorio.";
                    return;
                }
                if (!Regex.IsMatch(txtTipo.Text.Trim(), "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El tipo de equipo solo puede contener letras y espacios.";
                    return;
                }

                // Validar modelo (solo que no esté vacío, puede tener letras y números)
                if (string.IsNullOrWhiteSpace(txtModelo.Text.Trim()))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El modelo es obligatorio.";
                    return;
                }

                var eQ = new EquiposMO
                {
                    ClienteID = int.Parse(ddlClientes.SelectedValue),
                    TipoEquipo = txtTipo.Text.Trim(),
                    Modelo = txtModelo.Text.Trim()
                };
                _service.Crear(eQ);
                pnlNuevo.Visible = false; CargarGrilla();
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Equipo guardado.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void gvEquipos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvEquipos.EditIndex = e.NewEditIndex; CargarGrilla();
        }

        protected void gvEquipos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvEquipos.EditIndex = -1; CargarGrilla();
        }

        protected void gvEquipos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvEquipos.DataKeys[e.RowIndex].Value);
            GridViewRow r = gvEquipos.Rows[e.RowIndex];

            var tipoEquipo = ((TextBox)r.Cells[2].Controls[0]).Text.Trim();
            var modelo = ((TextBox)r.Cells[3].Controls[0]).Text.Trim();

            // Validar tipo de equipo
            if (string.IsNullOrWhiteSpace(tipoEquipo))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El tipo de equipo es obligatorio.";
                return;
            }
            if (!Regex.IsMatch(tipoEquipo, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El tipo de equipo solo puede contener letras y espacios.";
                return;
            }

            // Validar modelo
            if (string.IsNullOrWhiteSpace(modelo))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El modelo es obligatorio.";
                return;
            }

            var eq = new EquiposMO
            {
                EquipoID = id,
                ClienteID = int.Parse(((TextBox)r.Cells[1].Controls[0]).Text.Trim()),
                TipoEquipo = tipoEquipo,
                Modelo = modelo
            };
            _service.Actualizar(eq);
            gvEquipos.EditIndex = -1; CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Equipo actualizado.";
        }

        protected void gvEquipos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvEquipos.DataKeys[e.RowIndex].Value);
            _service.Eliminar(id); CargarGrilla();
            lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Equipo eliminado.";
        }
    }
}
