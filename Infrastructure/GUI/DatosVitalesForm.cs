using Clinica.Models;
using System;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class DatosVitalesForm : Form
    {
        TextBox txtPacienteCedula;
        NumericUpDown numPresion;
        NumericUpDown numTemp;
        NumericUpDown numFC;
        NumericUpDown numSPO2;

        public DatosVitalesForm()
        {
            Text = "Registrar Datos Vitales";
            Width = 400;
            Height = 300;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            txtPacienteCedula = new TextBox(); panel.Controls.Add(txtPacienteCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Presion Arterial" }, 0, 1);
            numPresion = new NumericUpDown { DecimalPlaces = 1, Maximum = 500 }; panel.Controls.Add(numPresion, 1, 1);

            panel.Controls.Add(new Label { Text = "Temperatura (°C)" }, 0, 2);
            numTemp = new NumericUpDown { DecimalPlaces = 1, Maximum = 50 }; panel.Controls.Add(numTemp, 1, 2);

            panel.Controls.Add(new Label { Text = "Frecuencia Cardiaca" }, 0, 3);
            numFC = new NumericUpDown { Maximum = 300 }; panel.Controls.Add(numFC, 1, 3);

            panel.Controls.Add(new Label { Text = "Saturacion O2" }, 0, 4);
            numSPO2 = new NumericUpDown { Maximum = 100 }; panel.Controls.Add(numSPO2, 1, 4);

            var btn = new Button { Text = "Registrar" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 5);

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
                PresionArterial = numPresion.Value,
                Temperatura = numTemp.Value,
                FrecuenciaCardiaca = (int)numFC.Value,
                SaturacionOxigeno = (int)numSPO2.Value
            };

            MessageBox.Show($"Datos vitales registrados para {paciente.NombreCompleto}");
            Close();
        }
    }
}
