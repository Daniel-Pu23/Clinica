using Clinica.Application.InputPorts;
using Clinica.Application.OutputPorts;
using Clinica.Domain.Entities;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Domain.Services
{
    public class ServicioHistoriaClinica : IPuertoEntradaHistoriaClinica
    {
        private readonly IRepositorioHistoriaClinica _repositorio;

        public ServicioHistoriaClinica(IRepositorioHistoriaClinica repositorio)
        {
            _repositorio = repositorio;
        }

        public bool CrearHistoria(HistoriaClinica historia, Usuario actor)
        {
            // Only medicos can create historia
            if (actor == null || actor.Rol != RolUsuario.Medico) return false;

            if (historia == null || historia.Paciente == null) return false;

            if (historia.RegistrosMedicos == null || historia.RegistrosMedicos.Count == 0) return false;

            // validate each registro
            foreach (var r in historia.RegistrosMedicos)
            {
                if (!EsRegistroValido(r)) return false;
            }

            _repositorio.Guardar(historia);
            return true;
        }

        public bool EditarRegistro(Guid historiaId, RegistroMedico registro, Usuario actor)
        {
            // Only medicos can edit registros
            if (actor == null || actor.Rol != RolUsuario.Medico) return false;

            if (registro == null || !EsRegistroValido(registro)) return false;

            var todas = _repositorio.ObtenerTodas();
            var historia = todas.FirstOrDefault(h => h.Id == historiaId);
            if (historia == null) return false;

            // find existing registro by Id
            var existente = historia.RegistrosMedicos.FirstOrDefault(r => r.Id == registro.Id);
            if (existente == null) return false;

            existente.Diagnostico = registro.Diagnostico;
            existente.Observaciones = registro.Observaciones;
            existente.Tratamiento = registro.Tratamiento;
            existente.Profesional = registro.Profesional;
            existente.FechaRegistro = registro.FechaRegistro;

            return _repositorio.Actualizar(historia);
        }

        public bool CerrarHistoria(Guid historiaId, Usuario actor)
        {
            // Only medicos can cerrar historias
            if (actor == null || actor.Rol != RolUsuario.Medico) return false;

            var todas = _repositorio.ObtenerTodas();
            var historia = todas.FirstOrDefault(h => h.Id == historiaId);
            if (historia == null) return false;

            // mark as closed - add a field if not present
            historia.FechaCierre = DateTime.Now;

            return _repositorio.Actualizar(historia);
        }

        public List<HistoriaClinica> ListarHistorias()
        {
            return _repositorio.ObtenerTodas();
        }

        public HistoriaClinica BuscarPorCedula(string cedula)
        {
            return _repositorio.ObtenerTodas()
                .FirstOrDefault(h => h.Paciente != null && h.Paciente.Cedula == cedula);
        }

        private bool EsRegistroValido(RegistroMedico r)
        {
            if (r == null) return false;
            if (r.FechaRegistro == default) return false;
            if (string.IsNullOrWhiteSpace(r.Diagnostico)) return false;
            if (string.IsNullOrWhiteSpace(r.Observaciones)) return false;
            if (r.Profesional == null) return false;
            if (r.Profesional.Rol != RolUsuario.Medico) return false;
            return true;
        }
    }
}
