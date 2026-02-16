using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EjercicioPrueba.LogsViewer
{
    public partial class VerLogs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarLogs();
            }
        }

        private void CargarLogs()
        {
            string connString = ConfigurationManager.ConnectionStrings["BIT_Restaurante_Conn"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connString))
            {
                // Traemos los últimos 50 movimientos
                string query = "SELECT TOP 50 TimeStamp, UserName, Message, Level FROM UserLogs ORDER BY TimeStamp DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvLogs.DataSource = dt;
                    gvLogs.DataBind();
                }
            }
        }
    }
}