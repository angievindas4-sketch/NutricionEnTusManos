using System;

namespace NutricionEnTusManos.Models
{
    public class MenuDiario
    {
        // Identificador del usuario para asociar el registro a una cuenta específica
        public string UsuarioCuenta { get; set; } = string.Empty;

        // Almacena el día exacto en que se realiza el consumo de alimentos
        public DateTime Fecha { get; set; }

        // Define si el registro pertenece a Desayuno, Almuerzo, Cena o Merienda
        public string TiempoComida { get; set; } = string.Empty;

        // Nombre descriptivo del producto o platillo consumido
        public string AlimentoNombre { get; set; } = string.Empty;

        // Valor energético total del alimento ingresado
        public double Calorias { get; set; }

        // Aporte de proteínas en gramos para el control de macronutrientes
        public double Proteinas { get; set; }

        // Cantidad de carbohidratos en gramos presentes en la porción
        public double Carbohidratos { get; set; }

        // Contenido de lípidos o grasas totales en gramos
        public double Grasas { get; set; }

        // Porción o medida servida (ej: gramos, unidades o tazas)
        public double Cantidad { get; set; }
    }
}