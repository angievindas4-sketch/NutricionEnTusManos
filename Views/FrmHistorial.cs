using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Views
{
    public partial class FrmHistorial : Form
    {
        private FileService _fileService = new FileService();
        private List<MenuDiario> _todosLosRegistros;
        private Usuario _usuarioLogueado;

        public FrmHistorial(Usuario usuario)
        {
            InitializeComponent();
            this._usuarioLogueado = usuario;
        }

        private void FrmHistorial_Load(object sender, EventArgs e)
        {
            // 1. Cargamos el historial completo del usuario desde el CSV
            CargarDatos();
        }

        private void CargarDatos()
        {
            // Recuperamos todos los registros del CSV filtrados por la cuenta del usuario actual
            _todosLosRegistros = _fileService.CargarMenusUsuario(_usuarioLogueado.Cuenta);

            // 2. Forzamos el primer filtrado con la fecha de hoy
            ActualizarTablaPorFecha();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            // 3. Cada vez que cambies la fecha en el calendario, la tabla se actualiza
            ActualizarTablaPorFecha();
        }

        private void ActualizarTablaPorFecha()
        {
            // Validamos que la lista no sea nula antes de usar LINQ
            if (_todosLosRegistros == null) return;

            DateTime fechaBuscada = dtpFecha.Value.Date;

            // LINQ: Filtramos la lista por la fecha seleccionada en el calendario
            var registrosDelDia = _todosLosRegistros
                .Where(x => x.Fecha.Date == fechaBuscada)
                .ToList();

            // Refrescamos el DataGridView
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = registrosDelDia;

            // Ocultamos columnas que no queremos que el usuario vea (opcional)
            if (dgvHistorial.Columns["UsuarioCuenta"] != null) dgvHistorial.Columns["UsuarioCuenta"].Visible = false;

            // 4. Actualizamos los Totales en los Labels
            double totalKcal = registrosDelDia.Sum(x => x.Calorias);
            double totalProt = registrosDelDia.Sum(x => x.Proteinas);
            double totalCarb = registrosDelDia.Sum(x => x.Carbohidratos);
            double totalGrasa = registrosDelDia.Sum(x => x.Grasas);

            lblTotalKcalDia.Text = $"Calorías consumidas este día: {totalKcal:N2}";

            // Si creaste más labels para los otros macros, agrégalos aquí:
            // lblTotalProtDia.Text = $"Proteínas: {totalProt:N2}g";
        }

        private void dgvHistorial_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtpFecha_ValueChanged_1(object sender, EventArgs e)
        {
            // 1. Obtenemos la fecha que el usuario seleccionó en el calendario
            DateTime fechaSeleccionada = dtpFecha.Value.Date;

            // 2. Filtramos la lista global de registros por esa fecha exacta
            // Usamos .Date para asegurar que la comparación ignore las horas
            var registrosDelDia = _todosLosRegistros
                .Where(x => x.Fecha.Date == fechaSeleccionada)
                .ToList();

            // 3. Actualizamos la tabla (DataGridView) con los registros encontrados
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = registrosDelDia;

            // 4. Sumamos las calorías de los alimentos de ese día específico
            double total = registrosDelDia.Sum(x => x.Calorias);

            // 5. Mostramos el resultado en tu label usando el nombre correcto
            lblTotalKcalDia.Text = $"Calorías consumidas este día: {total:N2}";
        }
    }
}