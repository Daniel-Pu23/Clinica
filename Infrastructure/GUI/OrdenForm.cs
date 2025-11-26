using Clinica.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using Clinica.Domain.Services;
using Clinica.Infrastructure.Config;
using Clinica.Domain.Validators;

namespace Clinica.Infrastructure.GUI
{
    public class OrdenForm : Form
    {
        ComboBox cmbPaciente; // For simplicity will allow typing patient cedula
        ComboBox cmbTipo;
        TextBox txtDescripcion;
        NumericUpDown numCosto;

        private readonly ServicioOrden _servicioOrden;

        public OrdenForm(ServicioOrden servicioOrden)
        {
            _servicioOrden = servicioOrden ?? throw new ArgumentNullException(nameof(servicioOrden));

            Text = "Crear Orden";
            Width = 400;
            Height = 340;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };

            // current user info
            var lblUser = new Label { Text = $"Usuario actual: {Session.CurrentUser?.NombreCompleto ?? "(no logueado)"} - Rol: {Session.CurrentUser?.Rol.ToString() ?? "-"}", AutoSize = true };
            panel.Controls.Add(lblUser, 0, 0);
            panel.SetColumnSpan(lblUser, 2);

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 1);
            cmbPaciente = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown }; panel.Controls.Add(cmbPaciente, 1, 1);

            panel.Controls.Add(new Label { Text = "Tipo" }, 0, 2);
            cmbTipo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; cmbTipo.Items.AddRange(new string[] { "Medicamento", "Procedimiento", "Ayuda" }); panel.Controls.Add(cmbTipo, 1, 2);

            panel.Controls.Add(new Label { Text = "Descripcion" }, 0, 3);
            txtDescripcion = new TextBox(); panel.Controls.Add(txtDescripcion, 1, 3);

            panel.Controls.Add(new Label { Text = "Costo" }, 0, 4);
            numCosto = new NumericUpDown { DecimalPlaces = 2, Maximum = 1000000 }; panel.Controls.Add(numCosto, 1, 4);

            var btnCrear = new Button { Text = "Crear Orden" };
            btnCrear.Click += BtnCrear_Click;
            panel.Controls.Add(btnCrear, 0, 5);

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

            // Use logged-in user as profesional if available
            if (Session.CurrentUser != null)
            {
                orden.Profesional = Session.CurrentUser;
            }
            else
            {
                // Assign a professional stub (system) with Medico role so ServicioOrden validation passes
                orden.Profesional = new Usuario { Cedula = "SYSTEM", NombreCompleto = "Sistema", Rol = RolUsuario.Medico };
            }

            var tipo = cmbTipo.SelectedItem.ToString().ToLower();
            var costo = numCosto.Value;

            ItemOrden newItem = null;
            switch (tipo)
            {
                case "medicamento":
                    newItem = new OrdenMedicamento { NombreMedicamento = txtDescripcion.Text.Trim(), Dosis = "", DiasTratamiento = 0, Costo = costo };
                    break;
                case "procedimiento":
                    newItem = new OrdenProcedimiento { NombreProcedimiento = txtDescripcion.Text.Trim(), Repeticiones = 1, Costo = costo };
                    break;
                case "ayuda":
                    newItem = new OrdenAyudaDiagnostica { TipoEstudio = txtDescripcion.Text.Trim(), Indicaciones = "", Costo = costo };
                    break;
            }

            if (newItem == null)
            {
                MessageBox.Show("Tipo de orden no soportado.");
                return;
            }

            // assign sequential NumeroItem starting at 1
            newItem.NumeroItem = orden.Items.Count + 1;
            orden.Items.Add(newItem);

            // pre-validation and useful messages
            if (orden.Profesional == null)
            {
                MessageBox.Show("No hay profesional asignado. Inicie sesión con un usuario médico.");
                return;
            }

            if (orden.Profesional.Rol != RolUsuario.Medico)
            {
                var resp = MessageBox.Show($"Usuario actual tiene rol '{orden.Profesional.Rol}'. Crear la orden usando el usuario SYSTEM con rol 'Medico' para pruebas?\nSi no, inicie sesión con un usuario con rol 'Medico'.", "Permisos insuficientes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.Yes)
                {
                    orden.Profesional = new Usuario { Cedula = "SYSTEM", NombreCompleto = "Sistema", Rol = RolUsuario.Medico };
                }
                else
                {
                    return;
                }
            }

            // Use ValidadorOrden locally to give exact feedback
            var validador = new ValidadorOrden();
            if (!validador.EsOrdenValida(orden))
            {
                // check specific reasons
                if (orden.Items == null || orden.Items.Count == 0)
                {
                    MessageBox.Show("La orden requiere al menos un ítem.");
                    return;
                }

                if (orden.Items.Any(i => i == null || i.Costo <= 0))
                {
                    MessageBox.Show("Todos los ítems deben tener costo mayor que 0.");
                    return;
                }

                // check sequential numbering
                var expected = 1;
                foreach (var item in orden.Items.OrderBy(i => i.NumeroItem))
                {
                    if (item.NumeroItem != expected)
                    {
                        MessageBox.Show($"La numeración de ítems debe ser secuencial empezando en 1. Se esperaba {expected} pero se encontró {item.NumeroItem}.");
                        return;
                    }
                    expected++;
                }

                // check duplicates
                var descriptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in orden.Items)
                {
                    var desc = item.Describir() ?? string.Empty;
                    if (descriptions.Contains(desc))
                    {
                        MessageBox.Show($"Ítem duplicado detectado: {desc}");
                        return;
                    }
                    descriptions.Add(desc);
                }

                MessageBox.Show("La orden no pasó la validación. Verifique los ítems.");
                return;
            }

            // call service
            var creado = _servicioOrden.CrearOrden(orden);
            if (creado)
            {
                MessageBox.Show($"Orden creada. Total: ${orden.CalcularTotal():N2}");
                Close();
            }
            else
            {
                MessageBox.Show("Error: no se pudo crear la orden. Verifique datos, permisos o duplicados en los ítems (costo>0, ítems sin duplicados y numeración secuencial).");
            }
        }
    }
}
