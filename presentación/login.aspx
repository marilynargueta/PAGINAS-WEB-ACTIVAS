<%<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="Presentacion.Login" %>

<form runat="server">
    Usuario:
    <asp:TextBox ID="txtUsuario" runat="server" /><br /><br />

    Contraseña:
    <asp:TextBox ID="txtClave" runat="server" TextMode="Password" /><br /><br />

    <asp:Button ID="btnIngresar" runat="server"
        Text="Ingresar" OnClick="btnIngresar_Click" /><br /><br />

    <asp:Label ID="lblMensaje" runat="server" />
</form>
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="Presentacion.Login" %>

<form runat="server">
    Usuario:
    <asp:TextBox ID="TextBox1" runat="server" /><br /><br />

    Contraseña:
    <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" /><br /><br />

    <asp:Button ID="Button1" runat="server"
        Text="Ingresar" OnClick="btnIngresar_Click" /><br /><br />

    <asp:Label ID="Label1" runat="server" />
</form>
