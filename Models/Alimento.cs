using System;

namespace NutricionEnTusManos.Models
{
    // Esta es la CLASE que representa el modelo de un producto alimenticio
    public class Alimento
    {
        // Identificador único (importante para las estadísticas y búsquedas)
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        // Propiedades para los macronutrientes (Requisito del proyecto)
        public double Proteinas { get; set; }
        public double Carbohidratos { get; set; }
        public double Grasas { get; set; }
        public double Calorias { get; set; }

        // Medida del alimento (ej: 100g, 1 unidad)
        public string UnidadMedida { get; set; } = "100g";

        // Propiedad calculada para mostrar info rápida en la interfaz (Clean Code)
        public string InfoResumida => $"{Nombre} ({Calorias} kcal)";
    }
}