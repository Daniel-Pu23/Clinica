using Clinica.Application.InputPorts;
using Clinica.Models;
using System;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class PacienteForm : Form
    {
        TextBox txtCedula;
        TextBox txtNombre;
        TextBox txtTelefono;
        TextBox txtDireccion;
        TextBox txtCorreo;
        DateTimePicker dtpFecha;
        ComboBox cmbGenero;

        // Contacto
        TextBox txtContactoNombre;
        TextBox txtContactoTelefono;
        TextBox txtContactoParentesco;

        // Seguro
        TextBox txtAseguradora;
        TextBox txtPoliza;
        DateTimePicker dtpVigencia;
        CheckBox chkActivo;
        private readonly IPuertoEntradaPaciente _servicioPaciente;

        public PacienteForm(IPuertoEntradaPaciente servicioPaciente)
        {
            _servicioPaciente = servicioPaciente ?? throw new ArgumentNullException(nameof(servicioPaciente));

            Text = "Gestionar Paciente";
            Width = 500;
            Height = 600;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true };

            panel.Controls.Add(new Label { Text = "Cedula" }, 0, 0);
            txtCedula = new TextBox(); panel.Controls.Add(txtCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Nombre" }, 0, 1);
            txtNombre = new TextBox(); panel.Controls.Add(txtNombre, 1, 1);

            panel.Controls.Add(new Label { Text = "Telefono" }, 0, 2);
            txtTelefono = new TextBox(); panel.Controls.Add(txtTelefono, 1, 2);

            panel.Controls.Add(new Label { Text = "Direccion" }, 0, 3);
            txtDireccion = new TextBox(); panel.Controls.Add(txtDireccion, 1, 3);

            panel.Controls.Add(new Label { Text = "Correo" }, 0, 4);
            txtCorreo = new TextBox(); panel.Controls.Add(txtCorreo, 1, 4);

            panel.Controls.Add(new Label { Text = "Fecha Nac." }, 0, 5);
            dtpFecha = new DateTimePicker(); panel.Controls.Add(dtpFecha, 1, 5);

            panel.Controls.Add(new Label { Text = "Genero" }, 0, 6);
            cmbGenero = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; cmbGenero.Items.AddRange(Enum.GetNames(typeof(Genero))); panel.Controls.Add(cmbGenero, 1, 6);

            // Contacto
            panel.Controls.Add(new Label { Text = "Contacto - Nombre" }, 0, 7);
            txtContactoNombre = new TextBox(); panel.Controls.Add(txtContactoNombre, 1, 7);

            panel.Controls.Add(new Label { Text = "Contacto - Telefono" }, 0, 8);
            txtContactoTelefono = new TextBox(); panel.Controls.Add(txtContactoTelefono, 1, 8);

            panel.Controls.Add(new Label { Text = "Contacto - Parentesco" }, 0, 9);
            txtContactoParentesco = new TextBox(); panel.Controls.Add(txtContactoParentesco, 1, 9);

            // Seguro
            panel.Controls.Add(new Label { Text = "Aseguradora" }, 0, 10);
            txtAseguradora = new TextBox(); panel.Controls.Add(txtAseguradora, 1, 10);

            panel.Controls.Add(new Label { Text = "Numero Poliza" }, 0, 11);
            txtPoliza = new TextBox(); panel.Controls.Add(txtPoliza, 1, 11);

            panel.Controls.Add(new Label { Text = "Vigente Hasta" }, 0, 12);
            dtpVigencia = new DateTimePicker(); panel.Controls.Add(dtpVigencia, 1, 12);

            panel.Controls.Add(new Label { Text = "Activo" }, 0, 13);
            chkActivo = new CheckBox(); panel.Controls.Add(chkActivo, 1, 13);

            var btnGuardar = new Button { Text = "Crear Paciente" };
            btnGuardar.Click += BtnGuardar_Click;
            panel.Controls.Add(btnGuardar, 0, 14);

            Controls.Add(panel);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Cedula y Nombre son obligatorios.");
                return;
            }

            var paciente = new Paciente
            {
                Cedula = txtCedula.Text.Trim(),
                NombreCompleto = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                CorreoElectronico = txtCorreo.Text.Trim(),
                FechaNacimiento = dtpFecha.Value,
                Genero = (Genero)Enum.Parse(typeof(Genero), cmbGenero.SelectedItem?.ToString() ?? "Masculino")
            };

            paciente.ContactoEmergencia = new Contacto
            {
                NombreCompleto = txtContactoNombre.Text.Trim(),
                Telefono = txtContactoTelefono.Text.Trim(),
                Parentesco = txtContactoParentesco.Text.Trim()
            };

            paciente.Seguro = new SeguroMedico
            {
                NombreAseguradora = txtAseguradora.Text.Trim(),
                NumeroPoliza = txtPoliza.Text.Trim(),
                VigenteHasta = dtpVigencia.Value,
                Activo = chkActivo.Checked
            };

            bool creado = _servicioPaciente.RegistrarPaciente(paciente);
            if (creado)
                MessageBox.Show($"Paciente creado: {paciente.NombreCompleto}");
            else
                MessageBox.Show("Error: no se pudo crear el paciente (verifique datos o cedula duplicada).");

            if (creado) Close();
        }
    }
}
