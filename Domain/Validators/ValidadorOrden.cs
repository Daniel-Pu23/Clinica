using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Domain.Validators
{
    public class ValidadorOrden : IValidadorOrden
    {
        public bool EsOrdenValida(Orden orden)
        {
            if (orden == null) return false;
            if (orden.Items == null || orden.Items.Count == 0) return false;

            // Each item must have costo > 0
            if (orden.Items.Any(i => i == null || i.Costo <= 0)) return false;

            // Items must have sequential NumeroItem starting at 1
            var expected = 1;
            foreach (var item in orden.Items.OrderBy(i => i.NumeroItem))
            {
                if (item.NumeroItem != expected) return false;
                expected++;
            }

            // No duplicated items within same order based on description
            var descriptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in orden.Items)
            {
                var desc = item.Describir() ?? string.Empty;
                if (descriptions.Contains(desc)) return false;
                descriptions.Add(desc);
            }

            return true;
        }
    }
}
