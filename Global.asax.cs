using System;
using System.Web;

namespace ProyectoWebReparaciones1
{
    public class Global : HttpApplication
    {
        private const string LoginPath = "~/CapaVistas/Login.aspx";

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            var ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return;

            var path = (ctx.Request.AppRelativeCurrentExecutionFilePath ?? "").ToLowerInvariant();

            // Dejar pasar recursos estáticos y axd
            if (path.Contains("webresource.axd") || path.Contains("scriptresource.axd")) return;
            if (EsRecursoEstatico(path)) return;

            // Páginas públicas
            if (EsPublica(path)) return;

            // Check sesión
            if (ctx.Session["Usuario"] == null && !EsMismoDestino(path, LoginPath))
            {
                ctx.Response.Redirect(LoginPath, true);
            }
        }

        private static bool EsRecursoEstatico(string path) =>
            path.EndsWith(".css") || path.EndsWith(".js") || path.EndsWith(".png") ||
            path.EndsWith(".jpg") || path.EndsWith(".jpeg") || path.EndsWith(".gif") ||
            path.EndsWith(".svg") || path.EndsWith(".ico") || path.EndsWith(".woff") ||
            path.EndsWith(".woff2") || path.EndsWith(".ttf") || path.EndsWith(".map") ||
            path.EndsWith(".asmx") || path.EndsWith(".ashx");

        private static bool EsPublica(string path)
        {
            string[] whitelist =
            {
                "~/capavistas/login.aspx",
                //"~/default.aspx", // quita el comentario solo si tu default es pública
            };
            foreach (var p in whitelist) if (path == p) return true;
            return false;
        }

        private static bool EsMismoDestino(string currentPath, string targetVirtualPath)
        {
            var t = (VirtualPathUtility.ToAppRelative(targetVirtualPath) ?? "").ToLowerInvariant();
            return currentPath == t;
        }
    }
}
