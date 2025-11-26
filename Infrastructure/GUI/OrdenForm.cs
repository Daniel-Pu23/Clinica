using Clinica.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class OrdenForm : Form
    {
        ComboBox cmbPaciente; // For simplicity will allow typing patient cedula
        ComboBox cmbTipo;
        TextBox txtDescripcion;
        NumericUpDown numCosto;

        public OrdenForm()
        {
            Text = "Crear Orden";
            Width = 400;
            Height = 300;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            cmbPaciente = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown }; panel.Controls.Add(cmbPaciente, 1, 0);

            panel.Controls.Add(new Label { Text = "Tipo" }, 0, 1);
            cmbTipo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; cmbTipo.Items.AddRange(new string[] { "Medicamento", "Procedimiento", "Ayuda" }); panel.Controls.Add(cmbTipo, 1, 1);

            panel.Controls.Add(new Label { Text = "Descripcion" }, 0, 2);
            txtDescripcion = new TextBox(); panel.Controls.Add(txtDescripcion, 1, 2);

            panel.Controls.Add(new Label { Text = "Costo" }, 0, 3);
            numCosto = new NumericUpDown { DecimalPlaces = 2, Maximum = 1000000 }; panel.Controls.Add(numCosto, 1, 3);

            var btnCrear = new Button { Text = "Crear Orden" };
            btnCrear.Click += BtnCrear_Click;
            panel.Controls.Add(btnCrear, 0, 4);

            Controls.Add(panel);
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbPaciente.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text) || cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Paciente, tipo y descripcion son obligatorios.");
                return;
            }

            // For simplicity we create a patient stub with the cedula
            var paciente = new Paciente { Cedula = cmbPaciente.Text.Trim(), NombreCompleto = "Desconocido" };

            var orden = new Orden { Paciente = paciente };

            var tipo = cmbTipo.SelectedItem.ToString().ToLower();
            var costo = numCosto.Value;
            switch (tipo)
            {
                case "medicamento":
                    orden.Items.Add(new OrdenMedicamento { NombreMedicamento = txtDescripcion.Text.Trim(), Dosis = "", DiasTratamiento = 0, Costo = costo });
                    break;
                case "procedimiento":
                    orden.Items.Add(new OrdenProcedimiento { NombreProcedimiento = txtDescripcion.Text.Trim(), Repeticiones = 1, Costo = costo });
                    break;
                case "ayuda":
                    orden.Items.Add(new OrdenAyudaDiagnostica { TipoEstudio = txtDescripcion.Text.Trim(), Indicaciones = "", Costo = costo });
                    break;
            }

            MessageBox.Show($"Orden creada. Total: ${orden.CalcularTotal():N2}");
            Close();
        }
    }
}
