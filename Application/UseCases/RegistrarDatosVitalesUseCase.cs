using Clinica.Models;
using Clinica.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class RegistrarDatosVitalesUseCase
    {
        private readonly ServicioDatosVitales _servicioDatosVitales;

        public RegistrarDatosVitalesUseCase(ServicioDatosVitales servicioDatosVitales)
        {
            _servicioDatosVitales = servicioDatosVitales;
        }

        public void Ejecutar(Paciente paciente, int presionSistolica, int presionDiastolica, decimal temperatura, int frecuenciaCardiaca, int saturacionOxigeno)
        {
            var datos = new DatosVitales
            {
                Paciente = paciente,
                Fecha = DateTime.Now,
                PresionSistolica = presionSistolica,
                PresionDiastolica = presionDiastolica,
                Temperatura = temperatura,
                FrecuenciaCardiaca = frecuenciaCardiaca,
                SaturacionOxigeno = saturacionOxigeno
            };

            bool registrados = _servicioDatosVitales.Registrar(datos);

            if (registrados)
                Console.WriteLine($"Datos vitales registrados para {paciente.NombreCompleto} | T: {temperatura}°C | FC: {frecuenciaCardiaca} bpm");
            else
                Console.WriteLine("Error: no se pudieron registrar los datos vitales.");
        }
    }
}
