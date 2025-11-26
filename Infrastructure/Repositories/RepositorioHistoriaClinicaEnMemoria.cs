using Clinica.Application.OutputPorts;
using Clinica.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Infrastructure.Repositories
{
    public class RepositorioHistoriaClinicaEnMemoria : IRepositorioHistoriaClinica
    {
        private readonly List<HistoriaClinica> _historias = new List<HistoriaClinica>();

        public void Guardar(HistoriaClinica historia)
        {
            _historias.Add(historia);
        }

        public List<HistoriaClinica> ObtenerTodas()
        {
            return _historias;
        }

        public bool Actualizar(HistoriaClinica historia)
        {
            if (historia == null) return false;
            var existente = _historias.FirstOrDefault(h => h.Id == historia.Id);
            if (existente == null) return false;

            // actualizar campos relevantes disponibles en HistoriaClinica
            existente.Paciente = historia.Paciente ?? existente.Paciente;
            existente.RegistrosMedicos = historia.RegistrosMedicos ?? existente.RegistrosMedicos;
            existente.FechaCierre = historia.FechaCierre;

            return true;
        }
    }
}
