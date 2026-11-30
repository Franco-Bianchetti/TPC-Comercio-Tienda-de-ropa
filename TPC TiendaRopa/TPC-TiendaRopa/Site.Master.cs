using System;
using Dominio;
using Negocio;

namespace TPC_TiendaRopa
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        private bool esPaginaPublica()
        {
            string pagina = Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;

            return pagina.Contains("Login") ||
                   pagina.Contains("Registro") ||
                   pagina.Contains("RecuperarClave") ||
                   pagina.Contains("Error");
        }
        private bool esPaginaSoloAdmin()
        {
            string pagina = (Request.AppRelativeCurrentExecutionFilePath ?? string.Empty).ToLower();

            return pagina.Contains("marca") ||
                   pagina.Contains("proveedor") ||
                   pagina.Contains("tipo") ||
                   pagina.Contains("usuario") ||
                   pagina.Contains("compra") ||
                   pagina.Contains("reporte");
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (esPaginaPublica())
                return;

            // 1. Si no está logueado, manda al Login
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            // 2. Si está logueado pero es Vendedor e intenta entrar por URL a una sección de Admin
            if (esPaginaSoloAdmin() && !Seguridad.EsAdmin())
            {
                Session["error"] = "Acceso denegado. No tenés permisos de Administrador para ingresar a esta sección.";
                Response.Redirect("~/Error.aspx", true);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (esPaginaPublica())
            {
                menuPrincipal.Visible = false;
                panelUsuario.Visible = false;
                return;
            }

            menuPrincipal.Visible = true;

            bool esAdmin = Seguridad.EsAdmin();

            liMarcas.Visible = esAdmin;
            liProveedores.Visible = esAdmin;
            liTipos.Visible = esAdmin;
            liUsuarios.Visible = esAdmin;
            liCompras.Visible = esAdmin;
            liReportes.Visible = esAdmin;

            if (Session["Usuario"] != null)
            {
                panelUsuario.Visible = true;
                lblUsuario.Text = "Bienvenido: " + Session["Usuario"].ToString();
            }
            else
            {
                panelUsuario.Visible = false;
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx", false);
        }
    }
}