using Clinica.Domain.Services;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class GenerarFacturaUseCase
    {
        private readonly ServicioFactura _servicioFactura;

        public GenerarFacturaUseCase(ServicioFactura servicioFactura)
        {
            _servicioFactura = servicioFactura;
        }

        public void Ejecutar(Paciente paciente, decimal valorTotal)
        {
            var factura = new Factura
            {
                Paciente = paciente,
                ValorTotal = valorTotal
            };

            bool creada = _servicioFactura.CrearFactura(factura);

            if (creada)
                Console.WriteLine($"Factura generada para {paciente.NombreCompleto} | Total: ${factura.ValorTotal:N2} | Copago: ${factura.ValorCopago:N2}");
            else
                Console.WriteLine("Error: no se pudo crear la factura (verifique datos o valores).");
        }
    }
}
