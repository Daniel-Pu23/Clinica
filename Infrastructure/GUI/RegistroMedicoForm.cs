using Clinica.Models;
using System;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class RegistroMedicoForm : Form
    {
        TextBox txtPacienteCedula;
        TextBox txtDiagnostico;
        TextBox txtNotas;

        public RegistroMedicoForm()
        {
            Text = "Crear Registro Medico";
            Width = 400;
            Height = 300;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            txtPacienteCedula = new TextBox(); panel.Controls.Add(txtPacienteCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Diagnostico" }, 0, 1);
            txtDiagnostico = new TextBox(); panel.Controls.Add(txtDiagnostico, 1, 1);

            panel.Controls.Add(new Label { Text = "Notas" }, 0, 2);
            txtNotas = new TextBox(); panel.Controls.Add(txtNotas, 1, 2);

            var btn = new Button { Text = "Crear" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 3);

            Controls.Add(panel);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var errores = string.Empty;
            if (string.IsNullOrWhiteSpace(txtPacienteCedula.Text)) errores += "- Cédula del paciente es obligatoria.\n";
            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text)) errores += "- Diagnóstico es obligatorio.\n";

            if (!string.IsNullOrEmpty(errores))
            {
                MessageBox.Show($"Errores de validación:\n{errores}", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var paciente = new Paciente { Cedula = txtPacienteCedula.Text.Trim(), NombreCompleto = "Desconocido" };
            var registro = new RegistroMedico { Paciente = paciente, Diagnostico = txtDiagnostico.Text.Trim(), Observaciones = txtNotas.Text.Trim(), FechaRegistro = DateTime.Now };

            MessageBox.Show($"Registro creado para {registro.Paciente.NombreCompleto}");
            Close();
        }
    }
}
