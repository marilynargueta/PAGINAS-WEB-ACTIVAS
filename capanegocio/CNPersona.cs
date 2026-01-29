using System;
using capadato;

namespace capanegocio
{
    public class CNPersonas
    {
        CDPersona dal = new CDPersona();

        public bool Login(string usuario, string clave)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
                return false;

            return dal.ValidarUsuario(usuario, clave);
        }
    }
}
