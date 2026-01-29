using System;
using Negocio;

namespace Presentacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string clave = txtClave.Text;

            UsuarioNegocio negocio = new UsuarioNegocio();
            bool valido = negocio.ValidarUsuario(usuario, clave);

            if (valido)
                lblMensaje.Text = "Bienvenido al sistema";
            else
                lblMensaje.Text = "Usuario o contraseña incorrectos";
        }
    }
}
