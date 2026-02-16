<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VerLogs.aspx.cs" Inherits="EjercicioPrueba.LogsViewer.VerLogs" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Historial de Usuarios - BIT Restaurante</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css">
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container mt-5">
            <h2 class="mb-4">Board de Actividad y Logs</h2>
            <div class="card shadow">
                <div class="card-body">
                    <asp:GridView ID="gvLogs" runat="server" CssClass="table table-striped table-hover" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="TimeStamp" HeaderText="Fecha/Hora" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                            <asp:BoundField DataField="UserName" HeaderText="Usuario" />
                            <asp:BoundField DataField="Message" HeaderText="Acción Realizada" />
                            <asp:BoundField DataField="Level" HeaderText="Nivel" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>