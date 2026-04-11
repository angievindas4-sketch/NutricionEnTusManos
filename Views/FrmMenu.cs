using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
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
            _listaAlimentos = _fileService.CargarAlimentos();
            cmbAlimentos.DataSource = _listaAlimentos;
            cmbAlimentos.DisplayMember = "InfoResumida";

            if (cmbTiempos.Items.Count > 0) cmbTiempos.SelectedIndex = 0;

            // Carga el historial usando la propiedad 'Cuenta' del usuario
            _menuDelDia = _fileService.CargarMenusUsuario(_usuarioActual.Cuenta);
            ActualizarInterfaz();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var alimento = cmbAlimentos.SelectedItem as Alimento;
            if (alimento == null) return;

            double cant = (double)numCantidad.Value;
            var nuevoRegistro = CrearRegistroMenu(alimento, cant, cmbTiempos.Text, dtpFechaMenu.Value.Date);

            _menuDelDia.Add(nuevoRegistro);
            _fileService.GuardarMenu(nuevoRegistro);

            ActualizarInterfaz();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                var itemAEditar = dgvMenu.CurrentRow.DataBoundItem as MenuDiario;
                var alimentoBase = _listaAlimentos.FirstOrDefault(a => a.Nombre == itemAEditar?.AlimentoNombre);

                if (itemAEditar != null && alimentoBase != null)
                {
                    double nuevaCant = (double)numCantidad.Value;
                    double factor = (alimentoBase.UnidadMedida == "Unidad") ? nuevaCant : nuevaCant / 100.0;

                    itemAEditar.Cantidad = nuevaCant;
                    itemAEditar.Calorias = Math.Round(alimentoBase.Calorias * factor, 2);
                    itemAEditar.Proteinas = Math.Round(alimentoBase.Proteinas * factor, 2);
                    itemAEditar.Carbohidratos = Math.Round(alimentoBase.Carbohidratos * factor, 2);
                    itemAEditar.Grasas = Math.Round(alimentoBase.Grasas * factor, 2);
                    itemAEditar.TiempoComida = cmbTiempos.Text;
                    itemAEditar.Fecha = dtpFechaMenu.Value.Date;

                    _fileService.GuardarTodosLosMenus(_menuDelDia);
                    ActualizarInterfaz();
                    MessageBox.Show("Registro actualizado correctamente.", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                var itemAEliminar = dgvMenu.CurrentRow.DataBoundItem as MenuDiario;
                if (itemAEliminar != null)
                {
                    _menuDelDia.Remove(itemAEliminar);
                    _fileService.GuardarTodosLosMenus(_menuDelDia);
                    ActualizarInterfaz();
                    MessageBox.Show("El registro ha sido eliminado.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private MenuDiario CrearRegistroMenu(Alimento alimento, double cant, string tiempo, DateTime fecha)
        {
            double factor = (alimento.UnidadMedida == "Unidad") ? cant : cant / 100.0;
            return new MenuDiario
            {
                UsuarioCuenta = _usuarioActual.Cuenta,
                Fecha = fecha,
                TiempoComida = tiempo,
                AlimentoNombre = alimento.Nombre,
                Calorias = Math.Round(alimento.Calorias * factor, 2),
                Proteinas = Math.Round(alimento.Proteinas * factor, 2),
                Carbohidratos = Math.Round(alimento.Carbohidratos * factor, 2),
                Grasas = Math.Round(alimento.Grasas * factor, 2),
                Cantidad = cant
            };
        }

        private void ActualizarInterfaz()
        {
            dgvMenu.DataSource = null;
            // Asegúrate de que el control en el diseño se llame dtpFechaMenu
            var registrosFiltrados = _menuDelDia.Where(x => x.Fecha.Date == dtpFechaMenu.Value.Date).ToList();
            dgvMenu.DataSource = registrosFiltrados;

            if (dgvMenu.Columns["UsuarioCuenta"] != null) dgvMenu.Columns["UsuarioCuenta"].Visible = false;

            lblTotalKcal.Text = $"Total Calorías: {registrosFiltrados.Sum(x => x.Calorias):N2}";
            lblTotalProt.Text = $"Proteínas: {registrosFiltrados.Sum(x => x.Proteinas):N2}g";
            lblTotalCarb.Text = $"Carbohidratos: {registrosFiltrados.Sum(x => x.Carbohidratos):N2}g";
            lblTotalGrasa.Text = $"Grasas: {registrosFiltrados.Sum(x => x.Grasas):N2}g";
        }

        private void btnVerHistorial_Click(object sender, EventArgs e)
        {
            FrmHistorial ventanaHistorial = new FrmHistorial(_usuarioActual);
            ventanaHistorial.ShowDialog();
        }

        private void dtpFechaMenu_ValueChanged(object sender, EventArgs e)
        {
            ActualizarInterfaz();
        }
    }
}