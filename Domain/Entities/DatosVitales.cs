using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinica.Models
{
    public class DatosVitales
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime Fecha { get; set; } = DateTime.Now;

        public Paciente Paciente { get; set; }

        // Use decimal for values coming from NumericUpDown (Value is decimal)
        public decimal Temperatura { get; set; }           // °C
        public int FrecuenciaCardiaca { get; set; }      // latidos por minuto
        public int FrecuenciaRespiratoria { get; set; }  // respiraciones por minuto
        public int PresionSistolica { get; set; }        // mmHg
        public int PresionDiastolica { get; set; }       // mmHg
        public int SaturacionOxigeno { get; set; }       // %

        // association: debe registrarse en una visita o en un registro medico
        public Visita Visita { get; set; }
        public RegistroMedico RegistroMedico { get; set; }

        public string Descripcion()
        {
            return $"Temp: {Temperatura}°C, FC: {FrecuenciaCardiaca} lpm, FR: {FrecuenciaRespiratoria} rpm, PA: {PresionSistolica}/{PresionDiastolica} mmHg, SO2: {SaturacionOxigeno}%";
        }
    }
}
