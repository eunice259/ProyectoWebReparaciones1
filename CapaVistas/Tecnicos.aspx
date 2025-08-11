<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Tecnicos.aspx.cs"
    Inherits="ProyectoWebReparaciones1.CapaVistas.Tecnicos" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <title>Gestión de Técnicos</title>
  <style>
    .btn{display:inline-block;padding:8px 16px;border:0;border-radius:6px;cursor:pointer;color:#fff;font-weight:600;line-height:1;transition:background-color .2s,box-shadow .2s,transform .02s}
    .btn:focus{outline:none;box-shadow:0 0 0 3px rgba(24,188,156,.25)} .btn:active{transform:translateY(1px)}
    .btn-small{padding:6px 12px;border-radius:5px}
    .btn-primary{background:#18bc9c}.btn-primary:hover{background:#149174}
    .btn-secondary{background:#607d8b}.btn-secondary:hover{background:#4b6671}
    .btn-edit{background:#f39c12}.btn-edit:hover{background:#d98200}
    .btn-delete{background:#e74c3c}.btn-delete:hover{background:#c0392b}
    .menu{margin:12px 0 16px}
    .panel-form{margin:0 0 16px;padding:16px;border:1px solid #ccc;border-radius:6px;background:#f9f9f9}
    .panel-form table{width:100%} .panel-form td{padding:6px}
    .grid{width:100%;border-collapse:collapse}
    .grid th,.grid td{border:1px solid #ddd;padding:8px}
    .grid th{background:#f4f4f4} .grid .btn{margin-right:6px}
  </style>
</head>
<body>
<form id="form1" runat="server">

  <div style="margin:10px 0;">
    <asp:Button runat="server" Text="⟵ Volver al inicio" CssClass="btn btn-small btn-secondary"
        PostBackUrl="~/CapaVistas/Inicio.aspx" />
  </div>

  <div class="menu">
    <asp:Button ID="btnNuevo" runat="server" CssClass="btn btn-small btn-primary"
        Text="Ingresar técnico nuevo" OnClick="btnNuevo_Click" />
    <asp:Label ID="lblMensaje" runat="server" style="margin-left:12px;"></asp:Label>
  </div>

  <asp:Panel ID="pnlNuevo" runat="server" CssClass="panel-form" Visible="false">
    <h3 style="margin-top:0;">Nuevo Técnico</h3>
    <table>
      <tr><td>Nombre:</td><td><asp:TextBox ID="txtNombre" runat="server" /></td></tr>
      <tr><td>Especialidad:</td><td><asp:TextBox ID="txtEsp" runat="server" /></td></tr>
      <tr><td>Correo:</td><td><asp:TextBox ID="txtCorreo" runat="server" /></td></tr>
      <tr><td>Teléfono:</td><td><asp:TextBox ID="txtTelefono" runat="server" /></td></tr>
      <tr>
        <td></td>
        <td>
          <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-small btn-primary" Text="Guardar" OnClick="btnGuardar_Click" />
          <asp:Button ID="btnCancelar" runat="server" CssClass="btn btn-small btn-secondary" Text="Cancelar" OnClick="btnCancelar_Click" />
        </td>
      </tr>
    </table>
  </asp:Panel>

  <asp:GridView ID="gvTecnicos" runat="server" CssClass="grid" AutoGenerateColumns="False"
      DataKeyNames="TecnicoID"
      OnRowEditing="gvTecnicos_RowEditing"
      OnRowUpdating="gvTecnicos_RowUpdating"
      OnRowCancelingEdit="gvTecnicos_RowCancelingEdit"
      OnRowDeleting="gvTecnicos_RowDeleting">
    <Columns>
      <asp:BoundField DataField="TecnicoID" HeaderText="ID" ReadOnly="True" />
      <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
      <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
      <asp:BoundField DataField="CorreoElectronico" HeaderText="Correo" />
      <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
      <asp:TemplateField HeaderText="Acciones">
        <ItemTemplate>
          <asp:Button runat="server" Text="Editar" CommandName="Edit" CssClass="btn btn-small btn-edit" />
          <asp:Button runat="server" Text="Borrar" CommandName="Delete" CssClass="btn btn-small btn-delete"
              OnClientClick="return confirm('¿Seguro que desea borrar este técnico?');" />
        </ItemTemplate>
        <EditItemTemplate>
          <asp:Button runat="server" Text="Actualizar" CommandName="Update" CssClass="btn btn-small btn-primary" />
          <asp:Button runat="server" Text="Cancelar" CommandName="Cancel" CssClass="btn btn-small btn-secondary" />
        </EditItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>

</form>
</body>
</html>
