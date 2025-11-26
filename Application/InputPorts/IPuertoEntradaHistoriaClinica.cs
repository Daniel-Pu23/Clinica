using Clinica.Domain.Entities;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Application.InputPorts
{
    public interface IPuertoEntradaHistoriaClinica
    {
        bool CrearHistoria(HistoriaClinica historia, Usuario actor);
        bool EditarRegistro(Guid historiaId, RegistroMedico registro, Usuario actor);
        bool CerrarHistoria(Guid historiaId, Usuario actor);
        List<HistoriaClinica> ListarHistorias();
        HistoriaClinica BuscarPorCedula(string cedula);
    }
}
