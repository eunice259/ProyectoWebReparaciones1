<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="ProyectoWebReparaciones1.CapaVistas.Login"
    UnobtrusiveValidationMode="None" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Iniciar sesión</title>
    <meta charset="utf-8" />
    <style>
        body { font-family: Segoe UI, Arial; background:#f3f6f7; }
        .login-card{
            width:360px; margin:60px auto; background:#fff; border:1px solid #e5e5e5;
            border-radius:10px; padding:24px; box-shadow:0 6px 16px rgba(0,0,0,.06);
        }
        h1 { text-align:center; font-size:32px; margin-bottom:20px; color:#2c3e50; }
        h2{ margin:0 0 12px; color:#2c3e50; }
        .form-row{ margin-bottom:12px; }
        .form-row label{ display:block; margin-bottom:6px; }
        .form-row input[type=text], .form-row input[type=password]{
            width:100%; padding:10px 12px; border:1px solid #cfd8dc; border-radius:8px;
        }
        .btn{ width:100%; padding:10px 12px; border:0; border-radius:8px; cursor:pointer;
            background:#2d7cf1; color:#fff; font-weight:600; }
        .msg{ margin-top:10px; min-height:20px; display:block; }
        .val{ color:#c0392b; font-size:12px; display:block; margin-top:4px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Texto grande de bienvenida -->
        <h1>Bienvenido a REPAELECTRONIC</h1>

        <div class="login-card">
            <h2>Iniciar sesión</h2>

            <!-- Usuario -->
            <div class="form-row">
                <label for="txtUsuario">Usuario (solo letras)</label>
                <asp:TextBox ID="txtUsuario" runat="server" MaxLength="30"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsuario"
                    CssClass="val" ErrorMessage="El usuario es obligatorio." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtUsuario"
                    CssClass="val" ValidationExpression="^[A-Za-zÁÉÍÓÚáéíóúÑñ]+$"
                    ErrorMessage="El usuario solo puede contener letras (sin espacios ni números)." />
            </div>

            <!-- Contraseña -->
            <div class="form-row">
                <label for="txtClave">Contraseña (solo números)</label>
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="20"></asp:TextBox>
                <script>
                    (function () {
                        var el = document.getElementById('<%= txtClave.ClientID %>');
                        if (el) el.setAttribute('inputmode', 'numeric');
                    })();
                </script>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtClave"
                    CssClass="val" ErrorMessage="La contraseña es obligatoria." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtClave"
                    CssClass="val" ValidationExpression="^[0-9]+$"
                    ErrorMessage="La contraseña solo puede contener números." />
            </div>

            <!-- Botón -->
            <asp:Button ID="btnEntrar" runat="server" Text="Entrar" CssClass="btn" OnClick="btnEntrar_Click" />

            <!-- Mensajes -->
            <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>
            <asp:ValidationSummary runat="server" HeaderText="Revisa lo siguiente:" CssClass="val" />
        </div>
    </form>
</body>
</html>
