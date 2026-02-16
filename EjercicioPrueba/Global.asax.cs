using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Configuration; // Necesario para leer el web.config
using Serilog;
using Serilog.Sinks.MSSqlServer;

namespace EjercicioPrueba
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
           
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

      
            string connectionString = ConfigurationManager.ConnectionStrings["BIT_Restaurante_Conn"].ConnectionString;

            // 1. Configuración de Columnas para tu Board
            var columnOptions = new ColumnOptions();

            // Eliminamos XML innecesario para que el Board cargue rápido
            columnOptions.Store.Remove(StandardColumn.Properties);
            columnOptions.Store.Remove(StandardColumn.MessageTemplate);

            // Agregamos la columna UserName para que coincida con tu historial
            columnOptions.AdditionalColumns = new Collection<SqlColumn>
            {
                new SqlColumn { ColumnName = "UserName", DataType = SqlDbType.NVarChar, DataLength = 100 }
            };

            // 2. Inicialización de Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                // Log en Carpeta (C:\)
                .WriteTo.File(@"C:\BIT_Restaurante_Logs\log-.txt",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7)
                // Log en SQL Server (Para el Board de Actividad)
                .WriteTo.MSSqlServer(
                    connectionString: connectionString,
                    sinkOptions: new MSSqlServerSinkOptions
                    {
                        TableName = "UserLogs",
                        AutoCreateSqlTable = true 
                    },
                    columnOptions: columnOptions)
                .CreateLogger();

            // 3. Log de inicio (Aparecerá en el Board apenas abras el proyecto)
            Log.Information("Sistema BIT Restaurante Iniciado por el servidor BANEGAS");
        }

        void Application_End(object sender, EventArgs e)
        {
            // Cerramos el log correctamente para no perder datos
            Log.CloseAndFlush();
        }
    }
}