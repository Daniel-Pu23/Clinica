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

            // valid ranges
            if (datos.Temperatura < 30m || datos.Temperatura > 45m) return false;
            if (datos.FrecuenciaCardiaca < 30 || datos.FrecuenciaCardiaca > 200) return false;
            if (datos.FrecuenciaRespiratoria < 8 || datos.FrecuenciaRespiratoria > 60) return false;
            if (datos.PresionSistolica < 70 || datos.PresionSistolica > 200) return false;
            if (datos.PresionDiastolica < 40 || datos.PresionDiastolica > 120) return false;
            if (datos.SaturacionOxigeno < 50 || datos.SaturacionOxigeno > 100) return false;

            _registro.Add(datos);
            return true;
        }

        public List<DatosVitales> Listar()
        {
            return _registro.ToList();
        }
    }
}
