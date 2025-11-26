using Clinica.Application.InputPorts;
using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Clinica.Infrastructure.Config;
using Clinica.Domain.Services;

namespace Clinica.Infrastructure.GUI
{
    public class FacturaForm : Form
    {
        TextBox txtPacienteCedula;
        ListBox lbOrdenes;
        private readonly IPuertoEntradaFactura _servicioFactura;
        private readonly IRepositorioOrden _repositorioOrden;

        public FacturaForm(IPuertoEntradaFactura servicioFactura, IRepositorioOrden repositorioOrden)
        {
            _servicioFactura = servicioFactura ?? throw new ArgumentNullException(nameof(servicioFactura));
            _repositorioOrden = repositorioOrden ?? throw new ArgumentNullException(nameof(repositorioOrden));

            Text = "Generar Factura";
            Width = 500;
            Height = 400;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true };

            panel.Controls.Add(new Label { Text = "Paciente (Cedula)" }, 0, 0);
            txtPacienteCedula = new TextBox(); panel.Controls.Add(txtPacienteCedula, 1, 0);

            panel.Controls.Add(new Label { Text = "Seleccione órdenes (Ctrl+clic)" }, 0, 1);
            lbOrdenes = new ListBox { SelectionMode = SelectionMode.MultiExtended, Height = 200 }; panel.Controls.Add(lbOrdenes, 1, 1);

            var btn = new Button { Text = "Generar" };
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 2);

            Controls.Add(panel);

            Load += FacturaForm_Load;
        }

        private void FacturaForm_Load(object sender, EventArgs e)
        {
            lbOrdenes.Items.Clear();
            try
            {
                List<Orden> ordenes = null;
                try
                {
                    ordenes = _repositorioOrden.ObtenerTodas() ?? new List<Orden>();
                }
                catch (Exception ex)
                {
                    // show detailed error and try fallback to service
                    MessageBox.Show($"Error al obtener órdenes desde el repositorio:\n{ex}", "Error al cargar órdenes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    try
                    {
                        var servicioOrden = ServiceFactory.CreateServicioOrden();
                        ordenes = servicioOrden.ListarOrdenes() ?? new List<Orden>();
                    }
                    catch (Exception ex2)
                    {
                        MessageBox.Show($"Error al obtener órdenes desde el servicio (fallback):\n{ex2}", "Error al cargar órdenes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ordenes = new List<Orden>();
                    }
                }

                // add orders to listbox; use ToString for display
                foreach (var o in ordenes)
                {
                    lbOrdenes.Items.Add(o);
                }

                if (lbOrdenes.Items.Count == 0)
                {
                    lbOrdenes.Items.Add("-- No hay órdenes disponibles --");
                }

                // ensure listbox displays readable text
                lbOrdenes.DisplayMember = null; // use object's ToString
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar órdenes: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lbOrdenes.Items.Add("-- No hay órdenes disponibles --");
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPacienteCedula.Text))
            {
                MessageBox.Show("Cédula de paciente es obligatoria.");
                return;
            }

            var selected = lbOrdenes.SelectedItems.Cast<object>().Where(x => x is Orden).Cast<Orden>().ToList();
            if (selected == null || selected.Count == 0)
            {
                MessageBox.Show("Seleccione al menos una orden para facturar.");
                return;
            }

            var paciente = new Paciente { Cedula = txtPacienteCedula.Text.Trim(), NombreCompleto = "Desconocido" };
            var factura = new Factura { Paciente = paciente, Ordenes = selected };

            factura.RecalcularTotales();

            if (_servicioFactura.CrearFactura(factura))
            {
                MessageBox.Show($"Factura generada: Total ${factura.ValorTotal:N2} | Copago ${factura.ValorCopago:N2}");
                Close();
            }
            else
            {
                MessageBox.Show("Error al crear factura. Verifique datos y que las órdenes existan y valor total sea mayor a 0.");
            }
        }

        // Provide a simple representation for Orden displayed in listbox
        public override string ToString()
        {
            return base.ToString();
        }
    }
}
