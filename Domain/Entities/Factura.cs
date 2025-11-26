using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Models
{
    public class Factura
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public Paciente Paciente { get; set; }
        public List<Orden> Ordenes { get; set; } = new List<Orden>();

        public decimal ValorTotal { get; set; }
        public decimal ValorCopago { get; set; }

        public string Descripcion { get; set; }

        public void RecalcularTotales()
        {
            ValorTotal = (Ordenes?.Sum(o => o?.CalcularTotal() ?? 0m)) ?? 0m;
            ValorCopago = Math.Round(ValorTotal * 0.10m, 2);
        }

        public string ObtenerResumen()
        {
            return $"Factura creada para paciente {Paciente?.NombreCompleto} por valor total: $ {ValorTotal:N2} | Copago: $ {ValorCopago:N2}";
        }
    }
}
