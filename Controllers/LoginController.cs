using System.Collections.Generic;
using System.Linq;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Controllers
{
    public class LoginController
    {
        // Instancia del servicio de archivos para la recuperación de datos persistidos
        private FileService _fileService = new FileService();

        /// <summary>
        /// Valida las credenciales de acceso comparándolas con los registros del sistema.
        /// </summary>
        /// <param name="cuenta">Identificador único del usuario.</param>
        /// <param name="password">Contraseña asociada a la cuenta.</param>
        /// <returns>El objeto Usuario si la autenticación es exitosa; de lo contrario, null.</returns>
        public Usuario? Autenticar(string cuenta, string password)
        {
            // Verificación de nulidad para evitar procesos de búsqueda innecesarios
            if (string.IsNullOrEmpty(cuenta) || string.IsNullOrEmpty(password)) return null;

            // Recuperación de la colección completa de usuarios desde el origen de datos CSV
            List<Usuario> usuarios = _fileService.CargarUsuarios();

            // Ejecución de una consulta LINQ para localizar la primera coincidencia exacta de credenciales
            return usuarios.FirstOrDefault(u => u.Cuenta == cuenta && u.Password == password);
        }
    }
}