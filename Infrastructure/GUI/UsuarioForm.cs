using Clinica.Models;
using System;
using System.Windows.Forms;
using Clinica.Application.InputPorts;

namespace Clinica.Infrastructure.GUI
{
    public class UsuarioForm : Form
    {
        TextBox txtCedula;
        TextBox txtNombre;
        TextBox txtTelefono;
        TextBox txtDireccion;
        TextBox txtCorreo;
        DateTimePicker dtpFecha;
        TextBox txtNombreUsuario;
        TextBox txtContrasena;
        ComboBox cmbRol;
        private readonly IPuertoEntradaUsuario _servicioUsuario;

        public UsuarioForm(IPuertoEntradaUsuario servicioUsuario)
        {
            _servicioUsuario = servicioUsuario ?? throw new ArgumentNullException(nameof(servicioUsuario));

            Text = "Gestionar Usuario";
            Width = 400;
            Height = 500;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            panel.Controls.Add(new Label { Text = "Cedula" }, 0, 0); txtCedula = new TextBox(); panel.Controls.Add(txtCedula, 1, 0);
            panel.Controls.Add(new Label { Text = "Nombre" }, 0, 1); txtNombre = new TextBox(); panel.Controls.Add(txtNombre, 1, 1);
            panel.Controls.Add(new Label { Text = "Telefono" }, 0, 2); txtTelefono = new TextBox(); panel.Controls.Add(txtTelefono, 1, 2);
            panel.Controls.Add(new Label { Text = "Direccion" }, 0, 3); txtDireccion = new TextBox(); panel.Controls.Add(txtDireccion, 1, 3);
            panel.Controls.Add(new Label { Text = "Correo" }, 0, 4); txtCorreo = new TextBox(); panel.Controls.Add(txtCorreo, 1, 4);
            panel.Controls.Add(new Label { Text = "Fecha Nac." }, 0, 5); dtpFecha = new DateTimePicker(); panel.Controls.Add(dtpFecha, 1, 5);
            panel.Controls.Add(new Label { Text = "Usuario" }, 0, 6); txtNombreUsuario = new TextBox(); panel.Controls.Add(txtNombreUsuario, 1, 6);
            panel.Controls.Add(new Label { Text = "Contrasena" }, 0, 7); txtContrasena = new TextBox { UseSystemPasswordChar = true }; panel.Controls.Add(txtContrasena, 1, 7);
            panel.Controls.Add(new Label { Text = "Rol" }, 0, 8); cmbRol = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; cmbRol.Items.AddRange(Enum.GetNames(typeof(RolUsuario))); panel.Controls.Add(cmbRol, 1, 8);

            var btnGuardar = new Button { Text = "Crear Usuario" };
            btnGuardar.Click += BtnGuardar_Click;
            panel.Controls.Add(btnGuardar, 0, 9);

            Controls.Add(panel);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Cedula y Nombre son obligatorios.");
                return;
            }

            var usuario = new Usuario
            {
                Cedula = txtCedula.Text.Trim(),
                NombreCompleto = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                CorreoElectronico = txtCorreo.Text.Trim(),
                FechaNacimiento = dtpFecha.Value,
                NombreUsuario = txtNombreUsuario.Text.Trim(),
                Contrasena = txtContrasena.Text,
                Rol = (RolUsuario)Enum.Parse(typeof(RolUsuario), cmbRol.SelectedItem?.ToString() ?? "Medico")
            };

            // Use service to register user and show result
            bool creado = _servicioUsuario.RegistrarUsuario(usuario);
            if (creado)
                MessageBox.Show($"Usuario creado: {usuario.NombreCompleto}");
            else
                MessageBox.Show("Error: no se pudo crear el usuario (verifique datos o usuario duplicado).");

            if (creado) Close();
        }
    }
}
