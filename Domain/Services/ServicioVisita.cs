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
    public class ServicioVisita : IPuertoEntradaVisita
    {
        private readonly IRepositorioVisita _repositorio;

        public ServicioVisita(IRepositorioVisita repositorio)
        {
            _repositorio = repositorio;
        }

        public bool RegistrarVisita(Visita visita)
        {
            // Basic presence checks
            if (visita == null || visita.Paciente == null || visita.Profesional == null)
                return false;

            if (string.IsNullOrWhiteSpace(visita.MotivoConsulta))
                return false;

            // Fecha no puede ser futura
            if (visita.FechaHora > DateTime.Now)
                return false;

            // Profesional debe ser medico
            if (visita.Profesional.Rol != RolUsuario.Medico)
                return false;

            // Regla: un paciente no puede tener más de 2 visitantes simultáneos.
            // Como no hay campo de cierre de visita, consideramos "simultáneas" las registradas el mismo día.
            var todas = _repositorio.ObtenerTodas() ?? new List<Visita>();
            var mismasDelDia = todas.Where(v => v.Paciente != null && v.Paciente.Cedula == visita.Paciente.Cedula && v.FechaHora.Date == visita.FechaHora.Date).ToList();
            if (mismasDelDia.Count >= 2)
                return false;

            _repositorio.Guardar(visita);
            return true;
        }

        public List<Visita> ListarVisitas()
        {
            return _repositorio.ObtenerTodas();
        }

        public List<Visita> BuscarPorPaciente(string cedulaPaciente)
        {
            if (string.IsNullOrWhiteSpace(cedulaPaciente)) return new List<Visita>();
            var todas = _repositorio.ObtenerTodas();
            return todas.Where(v => v.Paciente != null && v.Paciente.Cedula == cedulaPaciente).ToList();
        }

        // Allow editing a visita only if actor is not Administrativo
        public bool ActualizarVisita(Visita visita, Usuario actor)
        {
            if (visita == null || actor == null) return false;
            if (actor.Rol == RolUsuario.Administrativo) return false;

            // Prevent setting a non-medico as professional when updating
            if (visita.Profesional != null && visita.Profesional.Rol != RolUsuario.Medico)
                return false;

            return _repositorio.Actualizar(visita);
        }
    }
}
