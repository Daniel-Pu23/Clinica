using System;
using System.Windows.Forms;
using Clinica.Infrastructure.Config;

namespace Clinica.Infrastructure.GUI
{
    public class FormMain : Form
    {
        public FormMain()
        {
            Text = "Clinica - Panel de Casos de Uso";
            Width = 600;
            Height = 400;

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };

            var lblUser = new Label { Text = $"Usuario: {Session.CurrentUser?.NombreCompleto ?? "(no logueado)"}", Width = 400 };

            var btnLogin = new Button { Text = "Login", Width = 100, Height = 30 };
            btnLogin.Click += (s, e) =>
            {
                using var login = new LoginForm(ServiceFactory.CreateServicioUsuario());
                if (login.ShowDialog() == DialogResult.OK)
                {
                    // actualizar label
                    lblUser.Text = $"Usuario: {Session.CurrentUser?.NombreCompleto ?? "(no logueado)"}";
                }
            };

            var btnUsuario = new Button { Text = "Usuarios", Width = 200, Height = 40 };
            btnUsuario.Click += (s, e) => new UsuarioForm(ServiceFactory.CreateServicioUsuario()).ShowDialog();

            var btnPaciente = new Button { Text = "Pacientes", Width = 200, Height = 40 };
            btnPaciente.Click += (s, e) => new PacienteForm(ServiceFactory.CreateServicioPaciente()).ShowDialog();

            var btnOrden = new Button { Text = "Ordenes", Width = 200, Height = 40 };
            btnOrden.Click += (s, e) => new OrdenForm(ServiceFactory.CreateServicioOrden()).ShowDialog();

            var btnFactura = new Button { Text = "Facturas", Width = 200, Height = 40 };
            btnFactura.Click += (s, e) => new FacturaForm(ServiceFactory.CreateServicioFactura(), ServiceFactory.CreateOrdenRepository()).ShowDialog();

            var btnVisita = new Button { Text = "Visitas", Width = 200, Height = 40 };
            btnVisita.Click += (s, e) => new VisitaForm(ServiceFactory.CreateServicioVisita()).ShowDialog();

            var btnRegistro = new Button { Text = "Registro Medico", Width = 200, Height = 40 };
            btnRegistro.Click += (s, e) => new RegistroMedicoForm().ShowDialog();

            var btnDatosVitales = new Button { Text = "Datos Vitales", Width = 200, Height = 40 };
            btnDatosVitales.Click += (s, e) => new DatosVitalesForm(ServiceFactory.CreateServicioDatosVitales()).ShowDialog();

            flow.Controls.AddRange(new Control[] { lblUser, btnLogin, btnUsuario, btnPaciente, btnOrden, btnFactura, btnVisita, btnRegistro, btnDatosVitales });

            Controls.Add(flow);
        }
    }
}
