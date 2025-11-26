using Clinica.Domain.Services;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.UseCases
{
    public class CrearOrdenUseCase
    {
        private readonly ServicioOrden _servicioOrden;

        public CrearOrdenUseCase(ServicioOrden servicioOrden)
        {
            _servicioOrden = servicioOrden;
        }

        public void Ejecutar(Paciente paciente, string tipoOrden, string descripcion, decimal costo)
        {
            var orden = new Orden
            {
                Paciente = paciente,
                FechaCreacion = DateTime.Now
            };

            switch (tipoOrden.ToLower())
            {
                case "medicamento":
                    orden.Items.Add(new OrdenMedicamento
                    {
                        NombreMedicamento = descripcion,
                        Dosis = "1 tableta cada 8h",
                        DiasTratamiento = 5,
                        Costo = costo
                    });
                    break;

                case "procedimiento":
                    orden.Items.Add(new OrdenProcedimiento
                    {
                        NombreProcedimiento = descripcion,
                        Repeticiones = 1,
                        Costo = costo
                    });
                    break;

                case "ayuda":
                    orden.Items.Add(new OrdenAyudaDiagnostica
                    {
                        TipoEstudio = descripcion,
                        Indicaciones = "Ninguna",
                        Costo = costo
                    });
                    break;

                default:
                    Console.WriteLine("Tipo de orden no válido.");
                    return;
            }

            bool creada = _servicioOrden.CrearOrden(orden);

            if (creada)
                Console.WriteLine($"Orden creada para {paciente.NombreCompleto} con {orden.Items.Count} ítem(s). Total: ${orden.CalcularTotal():N2}");
            else
                Console.WriteLine("No se pudo crear la orden.");
        }
    }
}
