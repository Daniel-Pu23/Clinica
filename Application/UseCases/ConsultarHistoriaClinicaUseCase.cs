using Clinica.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class ConsultarHistoriaClinicaUseCase
    {
        private readonly ServicioHistoriaClinica _servicioHistoriaClinica;

        public ConsultarHistoriaClinicaUseCase(ServicioHistoriaClinica servicioHistoriaClinica)
        {
            _servicioHistoriaClinica = servicioHistoriaClinica;
        }

        public void Ejecutar(string cedulaPaciente)
        {
            var historia = _servicioHistoriaClinica.BuscarPorCedula(cedulaPaciente);

            if (historia == null)
            {
                Console.WriteLine("No se encontró historia clínica para este paciente.");
                return;
            }

            Console.WriteLine($"Historia clínica del paciente {historia.Paciente.NombreCompleto}:");

            foreach (var registro in historia.RegistrosMedicos)
            {
                Console.WriteLine($" - {registro.FechaRegistro:dd/MM/yyyy}: {registro.Diagnostico} ({registro.Tratamiento})");
            }
        }
    }
}
