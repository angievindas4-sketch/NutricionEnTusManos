using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using NutricionEnTusManos.Models;

namespace NutricionEnTusManos.Services
{
    public class FileService
    {
        private readonly string rutaUsuarios = Path.Combine(Application.StartupPath, "Data", "usuarios.csv");
        private readonly string rutaProductos = Path.Combine(Application.StartupPath, "Data", "productos.csv");
        private readonly string rutaMenus = Path.Combine(Application.StartupPath, "Data", "menus.csv");

        public FileService()
        {
            try
            {
                string carpeta = Path.Combine(Application.StartupPath, "Data");
                if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

                if (!File.Exists(rutaUsuarios)) GenerarUsuariosIniciales();
                if (!File.Exists(rutaProductos)) GenerarProductosIniciales();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico al inicializar el sistema de archivos: " + ex.Message);
            }
        }

        // ==========================================
        // MÉTODOS DE VALIDACIÓN (LOGIN)
        // ==========================================

        public Usuario ValidarCredenciales(string cuenta, string clave)
        {
            try
            {
                // Cargamos todos los usuarios de la base de datos local
                List<Usuario> todosLosUsuarios = CargarUsuarios();

                // Buscamos el primero que coincida con ambos datos
                return todosLosUsuarios.FirstOrDefault(u =>
                    u.Cuenta.Equals(cuenta, StringComparison.OrdinalIgnoreCase) &&
                    u.Clave == clave);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar credenciales: " + ex.Message);
                return null;
            }
        }

        // ==========================================
        // MÉTODOS PARA USUARIOS
        // ==========================================

        public void GuardarUsuario(Usuario user)
        {
            try
            {
                bool archivoExiste = File.Exists(rutaUsuarios);

                string linea = $"{user.Cuenta},{user.Clave},{user.NombreCompleto},{user.Peso},{user.Altura}," +
                               $"{user.Edad},{user.Sexo},{user.Objetivo},{user.Actividad},{user.TipoDieta}";

                using (StreamWriter sw = new StreamWriter(rutaUsuarios, true))
                {
                    if (!archivoExiste)
                    {
                        sw.WriteLine("Cuenta,Clave,NombreCompleto,Peso,Altura,Edad,Sexo,Objetivo,Actividad,TipoDieta");
                    }
                    sw.WriteLine(linea);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al guardar usuario: " + ex.Message);
            }
        }

        public List<Usuario> CargarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                if (!File.Exists(rutaUsuarios)) return lista;

                string[] lineas = File.ReadAllLines(rutaUsuarios);
                for (int i = 1; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                    string[] datos = lineas[i].Split(',');

                    if (datos.Length >= 10)
                    {
                        lista.Add(new Usuario
                        {
                            Cuenta = datos[0],
                            Clave = datos[1],
                            NombreCompleto = datos[2],
                            Peso = double.Parse(datos[3]),
                            Altura = double.Parse(datos[4]),
                            Edad = int.Parse(datos[5]),
                            Sexo = (Genero)Enum.Parse(typeof(Genero), datos[6]),
                            Objetivo = (ObjetivoNutricional)Enum.Parse(typeof(ObjetivoNutricional), datos[7]),
                            Actividad = (NivelActividad)Enum.Parse(typeof(NivelActividad), datos[8]),
                            TipoDieta = datos[9]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la base de datos de usuarios: " + ex.Message);
            }
            return lista;
        }

        // ==========================================
        // MÉTODOS PARA ALIMENTOS (PRODUCTOS)
        // ==========================================

        public List<Alimento> CargarAlimentos()
        {
            List<Alimento> lista = new List<Alimento>();
            try
            {
                if (!File.Exists(rutaProductos)) return lista;

                string[] lineas = File.ReadAllLines(rutaProductos);
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith("Id") || string.IsNullOrWhiteSpace(linea)) continue;
                    string[] datos = linea.Split(',');

                    if (datos.Length >= 7)
                    {
                        lista.Add(new Alimento
                        {
                            Id = int.Parse(datos[0]),
                            Nombre = datos[1],
                            Proteinas = double.Parse(datos[2]),
                            Carbohidratos = double.Parse(datos[3]),
                            Grasas = double.Parse(datos[4]),
                            Calorias = double.Parse(datos[5]),
                            UnidadMedida = datos[6]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alimentos: " + ex.Message);
            }
            return lista;
        }

        // ==========================================
        // MÉTODOS PARA MENÚ DIARIO
        // ==========================================

        public void GuardarMenu(MenuDiario menu)
        {
            try
            {
                bool existe = File.Exists(rutaMenus);
                using (StreamWriter sw = new StreamWriter(rutaMenus, true))
                {
                    if (!existe) sw.WriteLine("Usuario,Fecha,Tiempo,Alimento,Kcal,Prot,Carb,Grasa,Cant");
                    sw.WriteLine($"{menu.UsuarioCuenta},{menu.Fecha:yyyy-MM-dd},{menu.TiempoComida},{menu.AlimentoNombre},{menu.Calorias},{menu.Proteinas},{menu.Carbohidratos},{menu.Grasas},{menu.Cantidad}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar el alimento: " + ex.Message);
            }
        }

        public void GuardarTodosLosMenus(List<MenuDiario> listaCompleta)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaMenus, false))
                {
                    sw.WriteLine("Usuario,Fecha,Tiempo,Alimento,Kcal,Prot,Carb,Grasa,Cant");
                    foreach (var m in listaCompleta)
                    {
                        sw.WriteLine($"{m.UsuarioCuenta},{m.Fecha:yyyy-MM-dd},{m.TiempoComida},{m.AlimentoNombre},{m.Calorias},{m.Proteinas},{m.Carbohidratos},{m.Grasas},{m.Cantidad}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar historial: " + ex.Message);
            }
        }

        public List<MenuDiario> CargarMenusUsuario(string cuenta)
        {
            List<MenuDiario> lista = new List<MenuDiario>();
            try
            {
                if (!File.Exists(rutaMenus)) return lista;

                string[] lineas = File.ReadAllLines(rutaMenus);
                for (int i = 1; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                    string[] d = lineas[i].Split(',');

                    if (d[0] == cuenta)
                    {
                        lista.Add(new MenuDiario
                        {
                            UsuarioCuenta = d[0],
                            Fecha = DateTime.Parse(d[1]),
                            TiempoComida = d[2],
                            AlimentoNombre = d[3],
                            Calorias = double.Parse(d[4]),
                            Proteinas = double.Parse(d[5]),
                            Carbohidratos = double.Parse(d[6]),
                            Grasas = double.Parse(d[7]),
                            Cantidad = double.Parse(d[8])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al recuperar historial: " + ex.Message);
            }
            return lista;
        }

        // ==========================================
        // GENERACIÓN INICIAL
        // ==========================================

        private void GenerarUsuariosIniciales()
        {
            try
            {
                string contenido = "Cuenta,Clave,NombreCompleto,Peso,Altura,Edad,Sexo,Objetivo,Actividad,TipoDieta\n" +
                    "Angie,1234,Emilia Núñez,88,1.58,38,Femenino,GanarMasa,Moderado,Baja en Carbohidratos";
                File.WriteAllText(rutaUsuarios, contenido);
            }
            catch { }
        }

        private void GenerarProductosIniciales()
        {
            try
            {
                string contenido = "Id,Nombre,Proteinas,Carbohidratos,Grasas,Calorias,Unidad\n" +
                    "1,Pechuga de Pollo,31,0,3.6,165,100g\n" +
                    "2,Arroz Blanco,2.7,28,0.3,130,100g\n" +
                    "3,Huevo,13,1.1,11,155,Unidad";
                File.WriteAllText(rutaProductos, contenido);
            }
            catch { }
        }
    }
}