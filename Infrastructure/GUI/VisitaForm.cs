using Clinica.Models;
using System;
using System.Windows.Forms;
using Clinica.Application.InputPorts;

namespace Clinica.Infrastructure.GUI
{
    public class VisitaForm : Form
    {
        TextBox txtPacienteCedula;
        TextBox txtMotivo;
        TextBox txtProfesional;
        TextBox txtObservaciones;
        private readonly IPuertoEntradaVisita _servicioVisita;

        public VisitaForm(IPuertoEntradaVisita servicioVisita)
        {
            _servicioVisita = servicioVisita ?? throw new ArgumentNullException(nameof(servicioVisita));

            Text = "Registrar Visita";
            Width = 400;
            Height = 300;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            txtPacienteCedula = new TextBox(); panel.Controls.Add(txtPacienteCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Motivo" }, 0, 1);
            txtMotivo = new TextBox(); panel.Controls.Add(txtMotivo, 1, 1);

            panel.Controls.Add(new Label { Text = "Profesional" }, 0, 2);
            txtProfesional = new TextBox(); panel.Controls.Add(txtProfesional, 1, 2);

            panel.Controls.Add(new Label { Text = "Observaciones" }, 0, 3);
            txtObservaciones = new TextBox(); panel.Controls.Add(txtObservaciones, 1, 3);

            var btn = new Button { Text = "Registrar" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 4);

            Controls.Add(panel);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPacienteCedula.Text) || string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Paciente y motivo son obligatorios.");
                return;
            }
            var profesional = new Usuario { NombreCompleto = txtProfesional.Text.Trim() };
            var paciente = new Paciente { Cedula = txtPacienteCedula.Text.Trim(), NombreCompleto = "Desconocido" };
            var visita = new Visita { Paciente = paciente, FechaHora = DateTime.Now, MotivoConsulta = txtMotivo.Text.Trim(), Profesional = profesional, Observaciones = txtObservaciones.Text.Trim() };

            bool creada = _servicioVisita.RegistrarVisita(visita);
            if (creada)
                MessageBox.Show($"Visita registrada para {visita.Paciente.NombreCompleto}");
            else
                MessageBox.Show("Error: no se pudo registrar la visita.");

            if (creada) Close();
        }
    }
}
