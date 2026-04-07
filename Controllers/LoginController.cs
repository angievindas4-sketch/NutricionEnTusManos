using System.Collections.Generic;
using System.Linq;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Controllers
{
    public class LoginController
    {
        private FileService _fileService = new FileService();

        public Usuario? Autenticar(string cuenta, string password)
        {
            if (string.IsNullOrEmpty(cuenta) || string.IsNullOrEmpty(password)) return null;

            // Cargamos todos los usuarios del archivo CSV
            List<Usuario> usuarios = _fileService.CargarUsuarios();

            // Buscamos el que coincida con las credenciales
            return usuarios.FirstOrDefault(u => u.Cuenta == cuenta && u.Password == password);
        }
    }
}