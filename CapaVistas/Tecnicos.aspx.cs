using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoWebReparaciones1.CapaLogica;
using ProyectoWebReparaciones1.CapaModelo;
using System.Text.RegularExpressions;

namespace ProyectoWebReparaciones1.CapaVistas
{
    public partial class Tecnicos : Page
    {
        private readonly TecnicoService _service = new TecnicoService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) { pnlNuevo.Visible = false; Cargar(); }
        }

        private void Cargar()
        {
            gvTecnicos.DataSource = _service.ObtenerTodos();
            gvTecnicos.DataBind();
        }

        private void Limpiar()
        {
            txtNombre.Text = txtEsp.Text = txtCorreo.Text = txtTelefono.Text = "";
            lblMensaje.Text = "";
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            pnlNuevo.Visible = !pnlNuevo.Visible;
            if (pnlNuevo.Visible) Limpiar();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var t = new TecnicosMO
                {
                    Nombre = txtNombre.Text.Trim(),
                    Especialidad = txtEsp.Text.Trim(),
                    CorreoElectronico = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                // Validar nombre
                if (string.IsNullOrWhiteSpace(t.Nombre))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre es obligatorio.";
                    return;
                }
                if (!Regex.IsMatch(t.Nombre, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre solo puede contener letras y espacios.";
                    return;
                }

                // Validar especialidad
                if (string.IsNullOrWhiteSpace(t.Especialidad))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "La especialidad es obligatoria.";
                    return;
                }
                if (!Regex.IsMatch(t.Especialidad, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "La especialidad solo puede contener letras y espacios.";
                    return;
                }

                // Validar teléfono
                if (!string.IsNullOrWhiteSpace(t.Telefono) && !Regex.IsMatch(t.Telefono, "^[0-9]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El teléfono solo puede contener números.";
                    return;
                }

                _service.Crear(t);
                pnlNuevo.Visible = false; Cargar();
                lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Técnico guardado.";
            }
            catch (Exception ex) { lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Error: " + ex.Message; }
        }

        protected void btnCancelar_Click(object sender, EventArgs e) { pnlNuevo.Visible = false; }

        protected void gvTecnicos_RowEditing(object sender, GridViewEditEventArgs e) { gvTecnicos.EditIndex = e.NewEditIndex; Cargar(); }
        protected void gvTecnicos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e) { gvTecnicos.EditIndex = -1; Cargar(); }

        protected void gvTecnicos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvTecnicos.DataKeys[e.RowIndex].Value);
                GridViewRow r = gvTecnicos.Rows[e.RowIndex];
                var t = new TecnicosMO
                {
                    TecnicoID = id,
                    Nombre = ((TextBox)r.Cells[1].Controls[0]).Text.Trim(),
                    Especialidad = ((TextBox)r.Cells[2].Controls[0]).Text.Trim(),
                    CorreoElectronico = ((TextBox)r.Cells[3].Controls[0]).Text.Trim(),
                    Telefono = ((TextBox)r.Cells[4].Controls[0]).Text.Trim()
                };

                // Validar nombre
                if (string.IsNullOrWhiteSpace(t.Nombre))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre es obligatorio.";
                    return;
                }
                if (!Regex.IsMatch(t.Nombre, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre solo puede contener letras y espacios.";
                    return;
                }

                // Validar especialidad
                if (string.IsNullOrWhiteSpace(t.Especialidad))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "La especialidad es obligatoria.";
                    return;
                }
                if (!Regex.IsMatch(t.Especialidad, "^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "La especialidad solo puede contener letras y espacios.";
                    return;
                }

                // Validar teléfono
                if (!string.IsNullOrWhiteSpace(t.Telefono) && !Regex.IsMatch(t.Telefono, "^[0-9]+$"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El teléfono solo puede contener números.";
                    return;
                }

                _service.Actualizar(t);
                gvTecnicos.EditIndex = -1; Cargar();
                lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Técnico actualizado.";
            }
            catch (Exception ex) { lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Error: " + ex.Message; }
        }

        protected void gvTecnicos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvTecnicos.DataKeys[e.RowIndex].Value);
                _service.Eliminar(id); Cargar();
                lblMensaje.ForeColor = System.Drawing.Color.Green; lblMensaje.Text = "Técnico eliminado.";
            }
            catch (Exception ex) { lblMensaje.ForeColor = System.Drawing.Color.Red; lblMensaje.Text = "Error: " + ex.Message; }
        }
    }
}
