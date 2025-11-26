using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Domain.Services
{
    public class ServicioDatosVitales
    {
        private readonly List<DatosVitales> _registro = new List<DatosVitales>();

        public bool Registrar(DatosVitales datos)
        {
            if (datos == null || datos.Paciente == null) return false;
            _registro.Add(datos);
            return true;
        }

        public List<DatosVitales> Listar()
        {
            return _registro.ToList();
        }
    }
}
