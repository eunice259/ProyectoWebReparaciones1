<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Inicio.aspx.cs"
    Inherits="ProyectoWebReparaciones1.CapaVistas.Inicio" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Inicio - Sistema de Reparaciones</title>
    <meta charset="utf-8" />
    <style>
        :root {
            --color-bg: #f4f7fa;
            --color-dark: #2c3e50;
            --color-nav: #34495e;
            --color-btn: #18bc9c;
            --color-hover: #149174;
            --color-text: #ecf0f1;
        }

        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }

        body, html {
            height: 100%;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            background: var(--color-bg);
        }

        .layout {
            display: flex;
            height: 100%;
        }

        /* Sidebar */
        .sidebar {
            width: 220px;
            background: var(--color-nav);
            padding: 30px 10px;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

            .sidebar h2 {
                color: var(--color-text);
                margin-bottom: 40px;
                font-size: 1.4rem;
                text-align: center;
            }

        .btn-menu {
            width: 100%;
            padding: 12px 20px;
            margin: 8px 0;
            background: var(--color-btn);
            color: var(--color-text);
            border: none;
            border-radius: 6px;
            font-size: 1rem;
            text-align: left;
            cursor: pointer;
            transition: background 0.2s ease-in-out;
        }

            .btn-menu:hover {
                background: var(--color-hover);
            }


        .main-content {
            flex: 1;
            padding: 40px;
        }

            .main-content h1 {
                color: var(--color-dark);
                margin-bottom: 20px;
            }

            .main-content p {
                color: var(--color-dark);
                font-size: 1rem;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="layout">
            <!-- Menú lateral -->
            <nav class="sidebar">
                <h2>Menú Principal</h2>

                <asp:Button ID="btnClientes" runat="server"
                    CssClass="btn-menu" Text="Clientes"
                    PostBackUrl="~/CapaVistas/Clientes.aspx" />

                <asp:Button ID="btnTecnicos" runat="server"
                    CssClass="btn-menu" Text="Técnicos"
                    PostBackUrl="~/CapaVistas/Tecnicos.aspx" />

                <asp:Button ID="btnEquipos" runat="server"
                    CssClass="btn-menu" Text="Equipos"
                    PostBackUrl="~/CapaVistas/Equipos.aspx" />

                <asp:Button ID="btnReparaciones" runat="server"
                    CssClass="btn-menu" Text="Reparaciones"
                    PostBackUrl="~/CapaVistas/Reparaciones.aspx" />

                <asp:Button ID="btnAsignaciones" runat="server"
                    CssClass="btn-menu" Text="Asignaciones"
                    PostBackUrl="~/CapaVistas/Asignaciones.aspx" />
                <asp:Button ID="btnDetallesReparacion" runat="server"
                    CssClass="btn-menu" Text="Detalles de Reparación"
                    PostBackUrl="~/CapaVistas/DetallesReparacion.aspx" />

                <asp:Button ID="btnAdmin" runat="server"
                    CssClass="btn-menu" Text="Administrador"
                    PostBackUrl="~/CapaVistas/Administrador.aspx" />
            </nav>



            </nav>

      <!-- Contenido principal -->
            <section class="main-content">
                <h1>Bienvenido al Sistema de Reparaciones Electronicas</h1>
                <div style="text-align: center; clear: both; padding-top: 20px;">
                    <h3 style="color: #2c3e50; font-size: 20px; margin-bottom: 20px;">Seleccione uno de los módulos en el menú lateral para iniciar.
                    </h3>


                    <img src="../Imagen/electronica.jpg"
                        alt="Imagen electrónica"
                        style="width: 500px; max-width: 90%; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.3); border: 2px solid #18bc9c;" />
                    <br></br>
                    <asp:Button ID="btnLogout" runat="server" Text="Cerrar sesión"
                        CssClass="btn btn-small btn-secondary" OnClick="btnLogout_Click" />

                </div>
    </form>
</body>
</html>
