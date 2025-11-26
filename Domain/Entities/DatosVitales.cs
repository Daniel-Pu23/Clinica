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
        public decimal PresionArterial { get; set; }     // form: single value (e.g., 120.5)
        public int SaturacionOxigeno { get; set; }       // %

        public string Descripcion()
        {
            return $"Temp: {Temperatura}°C, FC: {FrecuenciaCardiaca} lpm, FR: {FrecuenciaRespiratoria} rpm, PA: {PresionArterial} mmHg, SO2: {SaturacionOxigeno}%";
        }
    }
}
