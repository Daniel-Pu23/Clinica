using Clinica.Infrastructure.GUI;
using Clinica.Infrastructure.Config;

namespace clinicaForm
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Ensure services are created so DB and tables are validated at startup
            _ = ServiceFactory.GetConnectionString();
            _ = ServiceFactory.CreatePacienteRepository();
            _ = ServiceFactory.CreateUsuarioRepository();
            _ = ServiceFactory.CreateVisitaRepository();
            _ = ServiceFactory.CreateFacturaRepository();
            _ = ServiceFactory.CreateRegistroMedicoRepository();
            _ = ServiceFactory.CreateOrdenRepository();
            _ = ServiceFactory.CreateHistoriaRepository();

            Application.Run(new FormMain());
        }
    }
}