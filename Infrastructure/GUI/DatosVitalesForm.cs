using Clinica.Domain.Services;
using Clinica.Models;
using System;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class DatosVitalesForm : Form
    {
        TextBox txtPacienteCedula;
        NumericUpDown numPresionSys;
        NumericUpDown numPresionDia;
        NumericUpDown numTemp;
        NumericUpDown numFC;
        NumericUpDown numFR;
        NumericUpDown numSPO2;

        private readonly ServicioDatosVitales _servicio;

        public DatosVitalesForm(ServicioDatosVitales servicio)
        {
            _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));

            Text = "Registrar Datos Vitales";
            Width = 400;
            Height = 360;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            txtPacienteCedula = new TextBox(); panel.Controls.Add(txtPacienteCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Presion Sistólica" }, 0, 1);
            numPresionSys = new NumericUpDown { Maximum = 300 }; panel.Controls.Add(numPresionSys, 1, 1);

            panel.Controls.Add(new Label { Text = "Presion Diastólica" }, 0, 2);
            numPresionDia = new NumericUpDown { Maximum = 200 }; panel.Controls.Add(numPresionDia, 1, 2);

            panel.Controls.Add(new Label { Text = "Temperatura (°C)" }, 0, 3);
            numTemp = new NumericUpDown { DecimalPlaces = 1, Maximum = 50 }; panel.Controls.Add(numTemp, 1, 3);

            panel.Controls.Add(new Label { Text = "Frecuencia Cardiaca (lpm)" }, 0, 4);
            numFC = new NumericUpDown { Maximum = 300 }; panel.Controls.Add(numFC, 1, 4);

            panel.Controls.Add(new Label { Text = "Frecuencia Respiratoria (rpm)" }, 0, 5);
            numFR = new NumericUpDown { Maximum = 200 }; panel.Controls.Add(numFR, 1, 5);

            panel.Controls.Add(new Label { Text = "Saturacion O2 (%)" }, 0, 6);
            numSPO2 = new NumericUpDown { Maximum = 100 }; panel.Controls.Add(numSPO2, 1, 6);

            var btn = new Button { Text = "Registrar" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 7);

            Controls.Add(panel);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPacienteCedula.Text))
            {
                MessageBox.Show("Paciente es obligatorio.");
                return;
            }

            var paciente = new Paciente { Cedula = txtPacienteCedula.Text.Trim(), NombreCompleto = "Desconocido" };
            var datos = new DatosVitales
            {
                Paciente = paciente,
                Fecha = DateTime.Now,
                PresionSistolica = (int)numPresionSys.Value,
                PresionDiastolica = (int)numPresionDia.Value,
                Temperatura = numTemp.Value,
                FrecuenciaCardiaca = (int)numFC.Value,
                FrecuenciaRespiratoria = (int)numFR.Value,
                SaturacionOxigeno = (int)numSPO2.Value
            };

            var ok = _servicio.Registrar(datos);
            if (ok)
            {
                MessageBox.Show($"Datos vitales registrados para {paciente.NombreCompleto}");
                Close();
            }
            else
            {
                MessageBox.Show("Datos fuera de rango o inválidos. Verifique los valores ingresados.");
            }
        }
    }
}
