using GestorClientesApp.Controllers;
using GestorClientesApp.DataAccess;
using GestorClientesApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestorClientesApp.Views
{
    public partial class MainForm : Form
    {
        private readonly ClienteController _controller;
        private DataGridView dgvClientes;
        private TextBox txtBuscarId;
        private TextBox txtBuscarCiudad; // Agregado para buscar por ciudad

        public MainForm()
        {
            InitializeComponent();
            var repository = new CsvRepository();
            _controller = new ClienteController(repository);

            dgvClientes = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(dgvClientes);

            txtBuscarId = new TextBox
            {
                Name = "txtBuscarId",
                Location = new Point(10, 10), // Ajusta la ubicación según tu diseño
                Width = 120
            };
            Controls.Add(txtBuscarId);

            txtBuscarCiudad = new TextBox
            {
                Name = "txtBuscarCiudad",
                Location = new Point(140, 10), // Ajusta la ubicación según tu diseño
                Width = 120
            };
            Controls.Add(txtBuscarCiudad);
        }

        // 1. Doble clic en el botón Cargar
        private void btnCargar_Click(object sender, EventArgs e)
        {
            _controller.CargarDatos();
            int errores = _controller.ObtenerTotalErrores();
            MessageBox.Show($"Carga de datos finalizada.\nRegistros inválidos ignorados: {errores}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActualizarGrid(_controller.ListarOrdenadosPorEdad());
        }

        // 2. Doble clic en el botón Buscar ID
        private void btnBuscarId_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBuscarId.Text, out int id))
            {
                ActualizarGrid(_controller.BuscarPorId(id));
            }
            else
            {
                MessageBox.Show("Ingrese un ID numérico válido.");
            }
        }

        // 3. Doble clic en el botón Buscar Ciudad
        private void btnBuscarCiudad_Click(object sender, EventArgs e)
        {
            ActualizarGrid(_controller.ListarPorCiudad(txtBuscarCiudad.Text));
        }

        // 4. Doble clic en el botón Ordenar por Edad
        private void btnOrdenarEdad_Click(object sender, EventArgs e)
        {
            ActualizarGrid(_controller.ListarOrdenadosPorEdad());
        }

        // Método auxiliar que tú escribes para no repetir código
        private void ActualizarGrid(List<Cliente> datos)
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = datos;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

        }

    }
}
