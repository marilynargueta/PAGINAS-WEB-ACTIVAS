using System;
using capanegocio;

namespace Presentacion1
{
    public partial class Principal : System.Web.UI.Page
    {
        private readonly object lblMensaje;

        protected void Page_Load(object sender, EventArgs e)
        {
            bool acceso = bll.Login(txtUsuario.Text, txtClave.Text);

            if (acceso)
            {
                Response.Redirect("Principal.aspx");
            }
            else
            {
                blMensaje.Text = "Usuario o clave incorrectos";
            }
                
            }
        }
    }

    internal class blMensaje
    {
        internal static string Text;
    }

    internal class bll
    {
        internal static bool Login(object text1, object text2)
        {
            throw new NotImplementedException();
        }
    }

    internal class txtUsuario
    {
        internal static object Text;
    }

    internal class txtClave
    {
        internal static object Text;
    }
