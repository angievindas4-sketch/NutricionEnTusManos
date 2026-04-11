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

            List<Usuario> usuarios = _fileService.CargarUsuarios();

            // UNIFICACIÓN: Ahora usamos '.Clave' en lugar de '.Password'
            return usuarios.FirstOrDefault(u => u.Cuenta == cuenta && u.Clave == password);
        }
    }
}