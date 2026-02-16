using Serilog;
using Serilog.Context;

namespace EjercicioPrueba.Helpers
{
    public static class LoggerHelper
    {
        // Este método guarda el usuario y la acción en la base de datos 
        public static void RegistrarAccion(string username, string accion)
        {
            using (LogContext.PushProperty("UserName", username))
            {
                Log.Information(accion);
            }

         
        }

    }
}