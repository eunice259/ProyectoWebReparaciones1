<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Asignaciones.aspx.cs"
    Inherits="ProyectoWebReparaciones1.CapaVistas.Asignaciones" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <title>Asignaciones (Pendientes)</title>
  <style>
    .btn{display:inline-block;padding:8px 16px;border:0;border-radius:6px;cursor:pointer;color:#fff;font-weight:600;line-height:1;transition:background-color .2s,box-shadow .2s,transform .02s}
    .btn-small{padding:6px 12px;border-radius:5px}
    .btn-primary{background:#18bc9c}.btn-primary:hover{background:#149174}
    .btn-secondary{background:#607d8b}.btn-secondary:hover{background:#4b6671}
    .menu{margin:12px 0 16px}
    .grid{width:100%;border-collapse:collapse}.grid th,.grid td{border:1px solid #ddd;padding:8px}.grid th{background:#f4f4f4}
    .grid .btn{margin-right:6px}
  </style>
</head>
<body>
<form id="form1" runat="server">

  <div class="menu">
    <asp:Button runat="server" Text="⟵ Volver al inicio" CssClass="btn btn-small btn-secondary"
        PostBackUrl="~/CapaVistas/Inicio.aspx" />
    <asp:Button ID="btnRefrescar" runat="server" Text="Refrescar" CssClass="btn btn-small btn-primary"
        OnClick="btnRefrescar_Click" />
    <asp:Label ID="lblMsg" runat="server" style="margin-left:12px;"></asp:Label>
  </div>

  <h2>Pendientes de Asignación</h2>
  <asp:GridView ID="gvPendientes" runat="server" CssClass="grid" AutoGenerateColumns="False"
      DataKeyNames="ReparacionID"
      OnRowDataBound="gvPendientes_RowDataBound" OnRowCommand="gvPendientes_RowCommand">
    <Columns>
      <asp:BoundField DataField="ReparacionID" HeaderText="ID" />
      <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
      <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
      <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
      <asp:BoundField DataField="FechaSolicitud" HeaderText="Fecha ingreso" DataFormatString="{0:yyyy-MM-dd}" />
      <asp:BoundField DataField="Estado" HeaderText="Estado" />

      <%-- Técnico por fila --%>
      <asp:TemplateField HeaderText="Técnico">
        <ItemTemplate><asp:DropDownList ID="ddlTecnico" runat="server" /></ItemTemplate>
      </asp:TemplateField>

      <%-- Fecha por fila --%>
      <asp:TemplateField HeaderText="Fecha asignación">
        <ItemTemplate><asp:TextBox ID="txtFecha" runat="server" TextMode="Date" /></ItemTemplate>
      </asp:TemplateField>

      <%-- Botón asignar --%>
      <asp:TemplateField HeaderText="Acción">
        <ItemTemplate>
          <asp:Button runat="server" Text="Asignar" CssClass="btn btn-small btn-primary"
              CommandName="Asignar" CommandArgument="<%# Container.DataItemIndex %>" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>

</form>
</body>
</html>
