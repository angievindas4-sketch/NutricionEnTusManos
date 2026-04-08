namespace NutricionEnTusManos
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para el inicio de la aplicación.
        /// </summary>
        [STAThread] // Indica que el modelo de subprocesamiento de la aplicación es Single-Threaded Apartment
        static void Main()
        {
            // Inicialización de las configuraciones de entorno y renderizado de la aplicación
            ApplicationConfiguration.Initialize();

            // Lanzamiento del ciclo de vida de la aplicación iniciando con el formulario de Login
            Application.Run(new NutricionEnTusManos.Views.FrmLogin());
        }
    }
}