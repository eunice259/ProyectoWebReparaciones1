<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Administrador.aspx.cs"
    Inherits="ProyectoWebReparaciones1.CapaVistas.Administrador" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <title>Panel de Administración</title>
  <style>
    .btn{display:inline-block;padding:8px 16px;border:0;border-radius:6px;cursor:pointer;color:#fff;font-weight:600;line-height:1;transition:background-color .2s,box-shadow .2s,transform .02s}
    .btn-small{padding:6px 12px;border-radius:5px}
    .btn-primary{background:#18bc9c}.btn-primary:hover{background:#149174}
    .btn-secondary{background:#607d8b}.btn-secondary:hover{background:#4b6671}
    .grid{width:100%;border-collapse:collapse}.grid th,.grid td{border:1px solid #ddd;padding:8px}.grid th{background:#f4f4f4}
  </style>
</head>
<body>
<form id="form1" runat="server">

  <div style="margin:10px 0;">
    <asp:Button runat="server" Text="⟵ Volver al inicio" CssClass="btn btn-small btn-secondary"
        PostBackUrl="~/CapaVistas/Inicio.aspx" />
    <asp:Button ID="btnRefrescar" runat="server" Text="Refrescar" CssClass="btn btn-small btn-primary"
        OnClick="btnRefrescar_Click" />
    <asp:Label ID="lblMensaje" runat="server" style="margin-left:12px;"></asp:Label>
  </div>

  <asp:GridView ID="gvVistaGeneral" runat="server" CssClass="grid" AutoGenerateColumns="False">
    <Columns>
      <asp:BoundField DataField="ReparacionID" HeaderText="Rep." />
      <asp:BoundField DataField="Estado" HeaderText="Estado" />
      <asp:BoundField DataField="FechaReparacion" HeaderText="Fecha Sol." DataFormatString="{0:yyyy-MM-dd}" />
      <asp:BoundField DataField="EquipoID" HeaderText="Equipo" />
      <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
      <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
      <asp:BoundField DataField="ClienteID" HeaderText="ID Cliente" />
      <asp:BoundField DataField="NombreCliente" HeaderText="Cliente" />
      <asp:BoundField DataField="CorreoCliente" HeaderText="Correo" />
      <asp:BoundField DataField="TecnicoID" HeaderText="ID Técnico" />
      <asp:BoundField DataField="NombreTecnico" HeaderText="Técnico" />
      <asp:BoundField DataField="DetalleReparacion" HeaderText="Detalle" />
      <asp:BoundField DataField="FechaInicio" HeaderText="Inicio" DataFormatString="{0:yyyy-MM-dd}" />
      <asp:BoundField DataField="FechaFin" HeaderText="Fin" DataFormatString="{0:yyyy-MM-dd}" />
    </Columns>
  </asp:GridView>

</form>
</body>
</html>
