using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using NutricionEnTusManos.Models;

namespace NutricionEnTusManos.Services
{
    public class FileService
    {
        // Definición de las rutas de almacenamiento local para las entidades del sistema
        private readonly string rutaUsuarios = Path.Combine(Application.StartupPath, "Data", "usuarios.csv");
        private readonly string rutaProductos = Path.Combine(Application.StartupPath, "Data", "productos.csv");
        private readonly string rutaMenus = Path.Combine(Application.StartupPath, "Data", "menus.csv");

        public FileService()
        {
            try
            {
                // Verificación y creación del directorio de datos si no existe
                string carpeta = Path.Combine(Application.StartupPath, "Data");
                if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

                // Generación de archivos base en caso de ser la primera ejecución del software
                if (!File.Exists(rutaUsuarios)) GenerarUsuariosIniciales();
                if (!File.Exists(rutaProductos)) GenerarProductosIniciales();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico al inicializar el sistema de archivos: " + ex.Message);
            }
        }

        // ==========================================
        // MÉTODOS PARA USUARIOS
        // ==========================================

        // Serializa y anexa un nuevo objeto Usuario al archivo de texto
        public void GuardarUsuario(Usuario user)
        {
            try
            {
                bool archivoExiste = File.Exists(rutaUsuarios);
                // Construcción de la línea en formato delimitado por comas
                string linea = $"{user.Cuenta},{user.Password},{user.Nombre},{user.Peso},{user.Altura}," +
                               $"{user.Edad},{user.Sexo},{user.Objetivo},{user.Actividad},{user.TipoDieta}";

                using (StreamWriter sw = new StreamWriter(rutaUsuarios, true))
                {
                    // Inserta el encabezado solo si el archivo se está creando por primera vez
                    if (!archivoExiste)
                    {
                        sw.WriteLine("Cuenta,Password,Nombre,Peso,Altura,Edad,Sexo,Objetivo,Actividad,TipoDieta");
                    }
                    sw.WriteLine(linea);
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error de acceso al archivo: Asegúrese de que el archivo CSV no esté abierto en otro programa. " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al guardar usuario: " + ex.Message);
            }
        }

        // Recupera la lista completa de usuarios analizando el archivo línea por línea
        public List<Usuario> CargarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            try
            {
                if (!File.Exists(rutaUsuarios)) return lista;

                string[] lineas = File.ReadAllLines(rutaUsuarios);
                for (int i = 1; i < lineas.Length; i++) // Se omite la cabecera (i=0)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                    string[] datos = lineas[i].Split(',');

                    if (datos.Length >= 10)
                    {
                        // Mapeo manual de campos y conversión de tipos de datos
                        lista.Add(new Usuario
                        {
                            Cuenta = datos[0],
                            Password = datos[1],
                            Nombre = datos[2],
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

        // Carga el catálogo nutricional para su uso en los selectores de la interfaz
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

        // Registra una nueva entrada de consumo diario al final del historial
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

        // Sobrescribe el historial completo para reflejar eliminaciones o cambios masivos
        public void GuardarTodosLosMenus(List<MenuDiario> listaCompleta)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaMenus, false)) // false indica sobreescritura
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

        // Filtra y carga únicamente los consumos pertenecientes al usuario activo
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

                    if (d[0] == cuenta) // Validación de propiedad del registro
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

        // Poblado inicial de datos para pruebas y validación del sistema
        private void GenerarUsuariosIniciales()
        {
            try
            {
                string contenido = "Cuenta,Password,Nombre,Peso,Altura,Edad,Sexo,Objetivo,Actividad,TipoDieta\n" +
                    "Angie,1234,Angie,88,1.58,38,Femenino,GanarMasa,Moderado,Baja en Carbohidratos";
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