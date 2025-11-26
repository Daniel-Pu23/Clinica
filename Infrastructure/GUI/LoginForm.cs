using Clinica.Application.InputPorts;
using Clinica.Infrastructure.Config;
using Clinica.Models;
using System;
using System.Windows.Forms;

namespace Clinica.Infrastructure.GUI
{
    public class LoginForm : Form
    {
        TextBox txtUsuario;
        TextBox txtContrasena;
        private readonly IPuertoEntradaUsuario _servicioUsuario;

        public LoginForm(IPuertoEntradaUsuario servicioUsuario)
        {
            _servicioUsuario = servicioUsuario ?? throw new ArgumentNullException(nameof(servicioUsuario));

            Text = "Login";
            Width = 300;
            Height = 200;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            panel.Controls.Add(new Label { Text = "Usuario" }, 0, 0);
            txtUsuario = new TextBox(); panel.Controls.Add(txtUsuario, 1, 0);
            panel.Controls.Add(new Label { Text = "Contraseña" }, 0, 1);
            txtContrasena = new TextBox { UseSystemPasswordChar = true }; panel.Controls.Add(txtContrasena, 1, 1);

            var btn = new Button { Text = "Ingresar" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 2);

            Controls.Add(panel);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var user = _servicioUsuario.IniciarSesion(txtUsuario.Text.Trim(), txtContrasena.Text);
            if (user == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
                DialogResult = DialogResult.None;
                return;
            }

            Session.SetCurrentUser(user);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
