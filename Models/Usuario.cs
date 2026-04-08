using System;

namespace NutricionEnTusManos.Models
{
    // 1. ENUMS: Definen las opciones fijas para el usuario
    public enum ObjetivoNutricional { PerderGrasa, GanarMasa, Mantener }
    public enum NivelActividad { Sedentario, Moderado, Activo }
    public enum Genero { Masculino, Femenino }

    public class Usuario
    {
        // 2. PROPIEDADES (Datos del Usuario)
        public string Cuenta { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public double Peso { get; set; }
        public double Altura { get; set; }
        public int Edad { get; set; }
        public Genero Sexo { get; set; }
        public ObjetivoNutricional Objetivo { get; set; }
        public NivelActividad Actividad { get; set; }
        public string TipoDieta { get; set; } = "Estándar";

        // 3. MÉTODOS DE CÁLCULO

        // Calcula el Índice de Masa Corporal
        public double CalcularIMC()
        {
            if (Altura <= 0) return 0;
            return Math.Round(Peso / (Altura * Altura), 2);
        }

        // Devuelve el texto según el resultado del IMC
        public string ObtenerEstadoSalud()
        {
            double imc = CalcularIMC();
            if (imc < 18.5) return "Bajo peso";
            if (imc < 24.9) return "Peso normal";
            if (imc < 29.9) return "Sobrepeso";
            return "Obesidad";
        }

        // Calcula las calorías que el cuerpo quema al día según Harris-Benedict
        public double CalcularCaloriasMantenimiento()
        {
            double tmb;
            if (Sexo == Genero.Masculino)
                tmb = (10 * Peso) + (6.25 * Altura * 100) - (5 * Edad) + 5;
            else
                tmb = (10 * Peso) + (6.25 * Altura * 100) - (5 * Edad) - 161;

            double factor = Actividad switch
            {
                NivelActividad.Sedentario => 1.2,
                NivelActividad.Moderado => 1.55,
                NivelActividad.Activo => 1.725,
                _ => 1.2
            };
            return Math.Round(tmb * factor, 2);
        }

        // Calcula los gramos de Carbos, Proteínas y Grasas según el objetivo y tipo de dieta
        public (double carbs, double prot, double grasa, double kcalFinales) CalcularPlanPersonalizado()
        {
            double totalKcal = CalcularCaloriasMantenimiento();

            if (Objetivo == ObjetivoNutricional.PerderGrasa) totalKcal -= 500;
            else if (Objetivo == ObjetivoNutricional.GanarMasa) totalKcal += 300;

            double pCarbs = 0.40, pProt = 0.30, pGrasa = 0.30;

            if (TipoDieta == "Keto")
            {
                pCarbs = 0.05;
                pProt = 0.25;
                pGrasa = 0.70;
            }

            return (Math.Round((totalKcal * pCarbs) / 4, 1),
                    Math.Round((totalKcal * pProt) / 4, 1),
                    Math.Round((totalKcal * pGrasa) / 9, 1),
                    totalKcal);
        }

        // === MÉTODOS PARA REPORTES Y DASHBOARD ===

        // Nuevo método con lógica de estados nutricionales
        public string ObtenerEstadoCumplimiento(double kcalConsumidas)
        {
            var plan = CalcularPlanPersonalizado();
            double meta = plan.kcalFinales;

            // Si está entre el 90% y el 110% de la meta
            if (kcalConsumidas >= (meta * 0.9) && kcalConsumidas <= (meta * 1.1))
            {
                return "Logro alcanzado";
            }
            // Si se pasó del 110%
            else if (kcalConsumidas > (meta * 1.1))
            {
                return "Te excediste hoy";
            }
            // Si aún no llega al 90%
            else
            {
                return "Aún bajo la meta";
            }
        }

        // Se usa para el contador mensual (solo cuenta los días exitosos)
        public bool EsMetaCumplida(double kcalConsumidas)
        {
            return ObtenerEstadoCumplimiento(kcalConsumidas) == "Logro alcanzado";
        }
    }
}