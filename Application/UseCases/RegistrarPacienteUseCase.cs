using Clinica.Domain.Services;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class RegistrarPacienteUseCase
    {
        private readonly ServicioPaciente _servicioPaciente;

        public RegistrarPacienteUseCase(ServicioPaciente servicioPaciente)
        {
            _servicioPaciente = servicioPaciente;
        }

        public void Ejecutar(string cedula, string nombreCompleto, string telefono, string direccion, string correo, DateTime fechaNacimiento)
        {
            var nuevoPaciente = new Paciente
            {
                Cedula = cedula,
                NombreCompleto = nombreCompleto,
                Telefono = telefono,
                Direccion = direccion,
                CorreoElectronico = correo,
                FechaNacimiento = fechaNacimiento
            };

            bool registrado = _servicioPaciente.RegistrarPaciente(nuevoPaciente);

            if (registrado)
                Console.WriteLine($"Paciente registrado correctamente: {nombreCompleto}");
            else
                Console.WriteLine("Error: no se pudo registrar el paciente (datos inválidos o duplicados).");
        }
    }
}
