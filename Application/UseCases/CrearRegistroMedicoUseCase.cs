using Clinica.Domain.Services;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class CrearRegistroMedicoUseCase
    {
        private readonly ServicioRegistroMedico _servicioRegistroMedico;

        public CrearRegistroMedicoUseCase(ServicioRegistroMedico servicioRegistroMedico)
        {
            _servicioRegistroMedico = servicioRegistroMedico;
        }

        public void Ejecutar(Paciente paciente, string diagnostico, string tratamiento, string observaciones)
        {
            var registro = new RegistroMedico
            {
                Paciente = paciente,
                FechaRegistro = DateTime.Now,
                Diagnostico = diagnostico,
                Tratamiento = tratamiento,
                Observaciones = observaciones
            };

            bool creado = _servicioRegistroMedico.CrearRegistro(registro);

            if (creado)
                Console.WriteLine($"Registro médico creado para {paciente.NombreCompleto} | Diagnóstico: {diagnostico}");
            else
                Console.WriteLine("⚠Error: no se pudo crear el registro médico (verifique paciente o datos).");
        }
    }
}
