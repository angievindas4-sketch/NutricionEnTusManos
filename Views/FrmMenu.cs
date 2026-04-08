using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Views
{
    public partial class FrmMenu : Form
    {
        // Instancia del servicio para el manejo de persistencia de archivos CSV
        private FileService _fileService = new FileService();
        // Almacena la información del perfil que inició sesión
        private Usuario _usuarioActual;
        // Catálogo completo de alimentos disponibles en el sistema
        private List<Alimento> _listaAlimentos = new List<Alimento>();
        // Colección de registros de consumo realizados durante la sesión actual
        private List<MenuDiario> _menuDelDia = new List<MenuDiario>();

        public FrmMenu(Usuario usuario)
        {
            InitializeComponent();
            this._usuarioActual = usuario;
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            // Carga de datos desde el archivo al control ComboBox de alimentos
            _listaAlimentos = _fileService.CargarAlimentos();
            cmbAlimentos.DataSource = _listaAlimentos;
            cmbAlimentos.DisplayMember = "InfoResumida";

            // Establece el primer tiempo de comida como opción predeterminada
            if (cmbTiempos.Items.Count > 0) cmbTiempos.SelectedIndex = 0;

            // Recupera los registros previos del usuario desde el almacenamiento
            _menuDelDia = _fileService.CargarMenusUsuario(_usuarioActual.Cuenta);
            ActualizarInterfaz();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Valida que exista una selección válida antes de procesar
            if (cmbAlimentos.SelectedItem == null) return;

            var alimento = (Alimento)cmbAlimentos.SelectedItem;
            double cant = (double)numCantidad.Value;

            // Determina la proporción nutricional basada en la unidad de medida
            double factor = (alimento.UnidadMedida == "Unidad") ? cant : cant / 100.0;

            // Creación del objeto con los valores nutricionales calculados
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

            // Agrega el registro a la lista en memoria y lo escribe en el archivo físico
            _menuDelDia.Add(nuevoRegistro);
            _fileService.GuardarMenu(nuevoRegistro);

            ActualizarInterfaz();
        }

        private void ActualizarInterfaz()
        {
            // Actualiza el origen de datos del DataGridView para mostrar cambios
            dgvMenu.DataSource = null;
            dgvMenu.DataSource = _menuDelDia;

            // Oculta columnas técnicas que no son relevantes para el usuario final
            if (dgvMenu.Columns["UsuarioCuenta"] != null) dgvMenu.Columns["UsuarioCuenta"].Visible = false;

            // Ejecuta sumatorias mediante LINQ para actualizar los indicadores de totales
            lblTotalKcal.Text = $"Total Calorías: {_menuDelDia.Sum(x => x.Calorias):N2}";
            lblTotalProt.Text = $"Proteínas: {_menuDelDia.Sum(x => x.Proteinas):N2}g";
            lblTotalCarb.Text = $"Carbohidratos: {_menuDelDia.Sum(x => x.Carbohidratos):N2}g";
            lblTotalGrasa.Text = $"Grasas: {_menuDelDia.Sum(x => x.Grasas):N2}g";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verifica que haya una fila seleccionada en la tabla
            if (dgvMenu.CurrentRow != null)
            {
                // Extrae el objeto MenuDiario vinculado a la fila actual
                var itemAEliminar = (MenuDiario)dgvMenu.CurrentRow.DataBoundItem;

                // Remueve el elemento de la colección principal
                _menuDelDia.Remove(itemAEliminar);

                // Sobrescribe el archivo de datos con la lista ya actualizada
                _fileService.GuardarTodosLosMenus(_menuDelDia);

                // Refresca la UI y notifica la confirmación del proceso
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