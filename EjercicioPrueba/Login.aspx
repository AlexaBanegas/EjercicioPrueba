<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EjercicioPrueba.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login - BIT Restaurante</title>
</head>
<body>
    <form id="form1" runat="server">
        
        <div style="width: 300px; margin: 0 auto; padding-top: 50px; font-family: Arial;">
            <h2 style="text-align: center;">Acceso al Restaurante</h2>
            
            <label>Usuario:</label>
            <asp:TextBox ID="txtUsuario" runat="server" style="width: 100%; margin-bottom: 10px;"></asp:TextBox>
            <br />
            
            <label>Contraseña:</label>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" style="width: 100%; margin-bottom: 20px;"></asp:TextBox>
            <br />
            
            <asp:Button ID="btnLogin" runat="server" Text="Entrar" OnClick="btnLogin_Click" style="width: 100%; padding: 10px; cursor: pointer;" />
            <br />
            
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" style="display: block; margin-top: 10px; text-align: center;"></asp:Label>
        </div>

    </form>
</body>
</html>