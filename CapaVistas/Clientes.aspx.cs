using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaModelo;
using System.Text.RegularExpressions;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Clientes : Page
    {
        private readonly ClienteService _service = new ClienteService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlNuevo.Visible = false;
                CargarGrilla();
            }
        }

        private void CargarGrilla()
        {
            gvClientes.DataSource = _service.ObtenerTodos();
            gvClientes.DataBind();
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            lblMensaje.Text = "";
        }

        protected void btnNewCliente_Click(object sender, EventArgs e)
        {
            pnlNuevo.Visible = !pnlNuevo.Visible;
            if (pnlNuevo.Visible)
            {
                LimpiarCampos();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var c = new ClientesMO
                {
                    Nombre = txtNombre.Text.Trim(),
                    CorreoElectronico = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                // Validación mínima
                if (string.IsNullOrWhiteSpace(c.Nombre))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre es obligatorio.";
                    return;
                }

                // Validar que el nombre solo contenga letras y espacios
                if (!Regex.IsMatch(c.Nombre, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre solo puede contener letras y espacios.";
                    return;
                }

                // Validar que el teléfono solo contenga números (si se ingresó)
                if (!string.IsNullOrWhiteSpace(c.Telefono) && !Regex.IsMatch(c.Telefono, "^[0-9]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El teléfono solo puede contener números.";
                    return;
                }

                _service.Crear(c);

                LimpiarCampos();
                pnlNuevo.Visible = false;
                CargarGrilla();

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Cliente guardado correctamente.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al guardar: " + ex.Message;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlNuevo.Visible = false;
            LimpiarCampos();
        }

        // ---- GRIDVIEW CRUD ----
        protected void gvClientes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvClientes.EditIndex = e.NewEditIndex;
            CargarGrilla();
        }

        protected void gvClientes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvClientes.EditIndex = -1;
            CargarGrilla();
        }

        protected void gvClientes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvClientes.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvClientes.Rows[e.RowIndex];

                var c = new ClientesMO
                {
                    ClienteID = id,
                    Nombre = ((TextBox)row.Cells[1].Controls[0]).Text.Trim(),
                    CorreoElectronico = ((TextBox)row.Cells[2].Controls[0]).Text.Trim(),
                    Telefono = ((TextBox)row.Cells[3].Controls[0]).Text.Trim()
                };

                // Validar nombre en edición
                if (string.IsNullOrWhiteSpace(c.Nombre))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre es obligatorio.";
                    return;
                }
                if (!Regex.IsMatch(c.Nombre, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre solo puede contener letras y espacios.";
                    return;
                }

                // Validar teléfono en edición
                if (!string.IsNullOrWhiteSpace(c.Telefono) && !Regex.IsMatch(c.Telefono, "^[0-9]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El teléfono solo puede contener números.";
                    return;
                }

                _service.Actualizar(c);

                gvClientes.EditIndex = -1;
                CargarGrilla();

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Cliente actualizado.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al actualizar: " + ex.Message;
            }
        }

        protected void gvClientes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvClientes.DataKeys[e.RowIndex].Value);
                _service.Eliminar(id);
                CargarGrilla();

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Cliente eliminado.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al eliminar: " + ex.Message;
            }
        }
    }
}
