<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EjercicioPrueba._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row" style="margin-top: 20px;">
    <div class="col-md-12 text-center">
        <h3>Prueba de Sistema de Logs - BIT Restaurante</h3>
        <p>Presiona el botón para generar un historial de prueba.</p>
        
        <asp:Button ID="btnProbarLog" runat="server" Text="Generar Registro de Prueba" 
            CssClass="btn btn-primary btn-lg" OnClick="btnProbarLog_Click" />
        
        <br /><br />
        <a href="LogsViewer/VerLogs.aspx" class="btn btn-success">Ir al Board de Historial</a>
    </div>
</div>
   
</asp:Content>
