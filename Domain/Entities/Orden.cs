using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Models
{
    public class Orden
    {
        public Paciente Paciente { get; set; }
        public Usuario Profesional { get; set; }
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public List<ItemOrden> Items { get; set; } = new List<ItemOrden>();

        public decimal CalcularTotal()
        {
            return Items.Sum(i => i.Costo);
        }

        public override string ToString()
        {
            return $"Orden {Id} - Paciente: {Paciente?.Cedula ?? "N/A"} - Items: {Items.Count} - Total: ${CalcularTotal():N2}";
        }
    }
}
