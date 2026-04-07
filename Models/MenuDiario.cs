using System;

namespace NutricionEnTusManos.Models
{
    public class MenuDiario
    {
        // Al poner = string.Empty; eliminamos los avisos amarillos CS8618
        public string UsuarioCuenta { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public string TiempoComida { get; set; } = string.Empty;

        public string AlimentoNombre { get; set; } = string.Empty;

        public double Calorias { get; set; }
        public double Proteinas { get; set; }
        public double Carbohidratos { get; set; }
        public double Grasas { get; set; }
        public double Cantidad { get; set; }
    }
}