using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using EjercicioPrueba.Helpers;

namespace EjercicioPrueba
{
    public partial class Login : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["BIT_Restaurante_Conn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) { lblMensaje.Text = ""; }
        }


        private byte[] CalcularHash(string texto)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(texto));
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Text.Trim();

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
   
                    string query = "SELECT COUNT(1) FROM Usuarios WHERE Username = @user AND PasswordHash = @passHash";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.Add("@user", SqlDbType.VarChar).Value = user;
        
                    cmd.Parameters.Add("@passHash", SqlDbType.VarBinary).Value = CalcularHash(pass);

                    con.Open();
                    int existe = Convert.ToInt32(cmd.ExecuteScalar());

                    if (existe > 0)
                    {
                        LoggerHelper.RegistrarAccion(user, "Inicio de sesión seguro");
                        Response.Redirect("Default.aspx");
                    }
                    else
                    {
                        LoggerHelper.RegistrarAccion(user, "Fallo de acceso - Credenciales no coinciden");
                        lblMensaje.Text = "Acceso denegado.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error técnico: " + ex.Message;
            }
        }
    }
}