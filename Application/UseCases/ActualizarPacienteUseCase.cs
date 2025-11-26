using Clinica.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class ActualizarPacienteUseCase
    {
        private readonly ServicioPaciente _servicioPaciente;

        public ActualizarPacienteUseCase(ServicioPaciente servicioPaciente)
        {
            _servicioPaciente = servicioPaciente;
        }

        public void Ejecutar(string cedula, string nuevoTelefono, string nuevoCorreo)
        {
            bool actualizado = _servicioPaciente.ActualizarPaciente(cedula, nuevoTelefono, nuevoCorreo);

            if (actualizado)
                Console.WriteLine($"Paciente con cédula {cedula} actualizado correctamente.");
            else
                Console.WriteLine("Error: paciente no encontrado o datos inválidos.");
        }
    }
}
