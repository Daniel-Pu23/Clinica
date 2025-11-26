using System;
using Clinica.Application.OutputPorts;
using Clinica.Domain.Services;
using Clinica.Domain.Validators;
using Clinica.Infrastructure.Adapters;
using System.IO;
using System.Text.Json;

namespace Clinica.Infrastructure.Config
{
    public static class ServiceFactory
    {
        public static string GetConnectionString()
        {
            try
            {
                var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Infrastructure", "Config", "appsettings.json"));
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("ConnectionStrings").GetProperty("Default").GetString();
            }
            catch
            {
                // fallback default connection string
                return "Server=127.0.0.1;Port=3306;Database=clinica;Uid=root;Pwd=;SslMode=none;";
            }
        }

        public static IRepositorioPaciente CreatePacienteRepository()
        {
            return new RepositorioPacienteMySql(GetConnectionString());
        }

        public static IRepositorioUsuario CreateUsuarioRepository()
        {
            return new RepositorioUsuarioMySql(GetConnectionString());
        }

        public static IRepositorioVisita CreateVisitaRepository()
        {
            return new RepositorioVisitaMySql(GetConnectionString());
        }

        public static IRepositorioFactura CreateFacturaRepository()
        {
            // factura repository needs orden repository
            return new RepositorioFacturaMySql(GetConnectionString(), CreateOrdenRepository());
        }

        public static IRepositorioRegistroMedico CreateRegistroMedicoRepository()
        {
            return new RepositorioRegistroMedicoMySql(GetConnectionString());
        }

        // Try to create MySQL orden repository; if it fails, fall back to in-memory repository
        public static IRepositorioOrden CreateOrdenRepository()
        {
            try
            {
                return new RepositorioOrdenMySql(GetConnectionString());
            }
            catch (Exception ex)
            {
                // Log and return in-memory fallback
                Logger.Log($"Fallo al crear RepositorioOrdenMySql: {ex}");
                return new Clinica.Infrastructure.Repositories.RepositorioOrdenEnMemoria();
            }
        }

        public static IRepositorioHistoriaClinica CreateHistoriaRepository()
        {
            return new RepositorioHistoriaClinicaMySql(GetConnectionString());
        }

        // Services with validators where applicable
        public static ServicioPaciente CreateServicioPaciente()
        {
            return new ServicioPaciente(CreatePacienteRepository(), new ValidadorPaciente());
        }

        public static ServicioUsuario CreateServicioUsuario()
        {
            return new ServicioUsuario(CreateUsuarioRepository(), new ValidadorUsuario());
        }

        public static ServicioVisita CreateServicioVisita()
        {
            return new ServicioVisita(CreateVisitaRepository());
        }

        public static ServicioRegistroMedico CreateServicioRegistroMedico()
        {
            return new ServicioRegistroMedico(CreateRegistroMedicoRepository());
        }

        public static ServicioOrden CreateServicioOrden()
        {
            return new ServicioOrden(CreateOrdenRepository(), new ValidadorOrden());
        }

        public static ServicioFactura CreateServicioFactura()
        {
            return new ServicioFactura(CreateFacturaRepository());
        }

        public static ServicioHistoriaClinica CreateServicioHistoria()
        {
            return new ServicioHistoriaClinica(CreateHistoriaRepository());
        }

        public static ServicioDatosVitales CreateServicioDatosVitales()
        {
            return new ServicioDatosVitales();
        }
    }
}
