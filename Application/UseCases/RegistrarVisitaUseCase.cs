using Clinica.Domain.Services;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class RegistrarVisitaUseCase
    {
        private readonly ServicioVisita _servicioVisita;

        public RegistrarVisitaUseCase(ServicioVisita servicioVisita)
        {
            _servicioVisita = servicioVisita;
        }

        public void Ejecutar(Paciente paciente, string motivo, Usuario profesional, string observaciones)
        {
            var visita = new Visita
            {
                Paciente = paciente,
                FechaHora = DateTime.Now,
                MotivoConsulta = motivo,
                Profesional = profesional,
                Observaciones = observaciones
            };

            bool registrada = _servicioVisita.RegistrarVisita(visita);

            if (registrada)
                Console.WriteLine($"Visita registrada correctamente para {paciente.NombreCompleto} | Motivo: {motivo}");
            else
                Console.WriteLine("Error: no se pudo registrar la visita.");
        }
    }
}
