using Clinica.Models;
using System;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class FacturaForm : Form
    {
        TextBox txtPacienteCedula;
        NumericUpDown numValor;

        public FacturaForm()
        {
            Text = "Generar Factura";
            Width = 350;
            Height = 200;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            txtPacienteCedula = new TextBox(); panel.Controls.Add(txtPacienteCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Valor Total" }, 0, 1);
            numValor = new NumericUpDown { DecimalPlaces = 2, Maximum = 1000000 }; panel.Controls.Add(numValor, 1, 1);

            var btn = new Button { Text = "Generar" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 2);

            Controls.Add(panel);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPacienteCedula.Text) || numValor.Value <= 0)
            {
                MessageBox.Show("Cedula y valor deben ser proporcionados.");
                return;
            }

            var paciente = new Paciente { Cedula = txtPacienteCedula.Text.Trim(), NombreCompleto = "Desconocido" };
            var factura = new Factura { Paciente = paciente, ValorTotal = numValor.Value };

            MessageBox.Show($"Factura generada: Total ${factura.ValorTotal:N2}");
            Close();
        }
    }
}
