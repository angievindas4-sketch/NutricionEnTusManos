using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Views
{
    public partial class FrmMenu : Form
    {
        private FileService _fileService = new FileService();
        private Usuario _usuarioActual;
        private List<Alimento> _listaAlimentos = new List<Alimento>();
        private List<MenuDiario> _menuDelDia = new List<MenuDiario>();

        public FrmMenu(Usuario usuario)
        {
            InitializeComponent();
            this._usuarioActual = usuario;
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            // Cargar los 50 alimentos del CSV al ComboBox
            _listaAlimentos = _fileService.CargarAlimentos();
            cmbAlimentos.DataSource = _listaAlimentos;
            cmbAlimentos.DisplayMember = "InfoResumida"; // Muestra "Nombre (Kcal)"

            // Seleccionar el primer tiempo de comida por defecto
            if (cmbTiempos.Items.Count > 0) cmbTiempos.SelectedIndex = 0;

            // Cargar lo que el usuario ya comió hoy (si existe)
            _menuDelDia = _fileService.CargarMenusUsuario(_usuarioActual.Cuenta);
            ActualizarInterfaz();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbAlimentos.SelectedItem == null) return;

            var alimento = (Alimento)cmbAlimentos.SelectedItem;
            double cant = (double)numCantidad.Value;

            // Cálculo proporcional: la base de los datos es por 100g
            double factor = (alimento.UnidadMedida == "Unidad") ? cant : cant / 100.0;

            var nuevoRegistro = new MenuDiario
            {
                UsuarioCuenta = _usuarioActual.Cuenta,
                Fecha = DateTime.Now,
                TiempoComida = cmbTiempos.Text,
                AlimentoNombre = alimento.Nombre,
                Calorias = Math.Round(alimento.Calorias * factor, 2),
                Proteinas = Math.Round(alimento.Proteinas * factor, 2),
                Carbohidratos = Math.Round(alimento.Carbohidratos * factor, 2),
                Grasas = Math.Round(alimento.Grasas * factor, 2),
                Cantidad = cant
            };

            // Guardar en memoria y en el archivo CSV
            _menuDelDia.Add(nuevoRegistro);
            _fileService.GuardarMenu(nuevoRegistro);

            ActualizarInterfaz();
        }

        private void ActualizarInterfaz()
        {
            // Refrescar tabla
            dgvMenu.DataSource = null;
            dgvMenu.DataSource = _menuDelDia;

            // Formatear la tabla (Opcional para que se vea limpio)
            if (dgvMenu.Columns["UsuarioCuenta"] != null) dgvMenu.Columns["UsuarioCuenta"].Visible = false;

            // Sumar totales y mostrar en los Labels
            lblTotalKcal.Text = $"Total Calorías: {_menuDelDia.Sum(x => x.Calorias):N2}";
            lblTotalProt.Text = $"Proteínas: {_menuDelDia.Sum(x => x.Proteinas):N2}g";
            lblTotalCarb.Text = $"Carbohidratos: {_menuDelDia.Sum(x => x.Carbohidratos):N2}g";
            lblTotalGrasa.Text = $"Grasas: {_menuDelDia.Sum(x => x.Grasas):N2}g";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                // 1. Obtenemos el objeto que está en la fila seleccionada
                var itemAEliminar = (MenuDiario)dgvMenu.CurrentRow.DataBoundItem;

                // 2. Lo quitamos de la lista
                _menuDelDia.Remove(itemAEliminar);

                // 3. Guardamos la lista actualizada en el archivo (Sobreescribiendo)
                _fileService.GuardarTodosLosMenus(_menuDelDia);

                // 4. Refrescamos la pantalla
                ActualizarInterfaz();
                MessageBox.Show("Alimento eliminado del menú.");
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila en la tabla para eliminar.");
            }
        }
    }
}
