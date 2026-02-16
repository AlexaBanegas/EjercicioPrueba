using System;
using System.Web.UI;
using EjercicioPrueba.Helpers; // Importamos tu clase de ayuda

namespace EjercicioPrueba
{
    public partial class _Default : Page
    {
        protected void btnProbarLog_Click(object sender, EventArgs e)
        {
            try
            {
                // Usamos tu nombre para el registro oficial
                string usuarioSimulado = "Alexa_Admin";
                string accion = "Inicio exitoso del Board de Historial";

                // Registra en el archivo .txt y en la tabla UserLogs de SQL
                LoggerHelper.RegistrarAccion(usuarioSimulado, accion);

                Response.Write("<script>alert('Log guardado en base de datos.');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error técnico: " + ex.Message + "');</script>");
            }
        }
    }
}