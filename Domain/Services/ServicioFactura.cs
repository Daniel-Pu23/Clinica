using Clinica.Application.InputPorts;
using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Domain.Services
{
    public class ServicioFactura : IPuertoEntradaFactura
    {
        private readonly IRepositorioFactura _repositorio;

        public ServicioFactura(IRepositorioFactura repositorio)
        {
            _repositorio = repositorio;
        }

        public bool CrearFactura(Factura factura)
        {
            if (factura == null) return false;
            if (factura.Paciente == null) return false;

            // debe tener al menos una orden/servicio
            if (factura.Ordenes == null || factura.Ordenes.Count == 0) return false;

            // recalcular totales desde ordenes
            factura.RecalcularTotales();

            // no valores negativos o cero
            if (factura.ValorTotal <= 0) return false;

            // copago siempre 10% (ya calculado)
            _repositorio.Guardar(factura);
            return true;
        }

        public List<Factura> ListarFacturas()
        {
            return _repositorio.ObtenerTodas();
        }
    }
}
