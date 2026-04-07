using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using NutricionEnTusManos.Models;

namespace NutricionEnTusManos.Services
{
    public class FileService
    {
        // Definición de rutas consistentes dentro de la carpeta Data
        private readonly string rutaUsuarios = Path.Combine(Application.StartupPath, "Data", "usuarios.csv");
        private readonly string rutaProductos = Path.Combine(Application.StartupPath, "Data", "productos.csv");
        private readonly string rutaMenus = Path.Combine(Application.StartupPath, "Data", "menus.csv");

        public FileService()
        {
            string carpeta = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

            if (!File.Exists(rutaUsuarios)) GenerarUsuariosIniciales();
            if (!File.Exists(rutaProductos)) GenerarProductosIniciales();
        }

        // ==========================================
        // MÉTODOS PARA USUARIOS
        // ==========================================
        public void GuardarUsuario(Usuario user)
        {
            try
            {
                bool archivoExiste = File.Exists(rutaUsuarios);
                string linea = $"{user.Cuenta},{user.Password},{user.Nombre},{user.Peso},{user.Altura}," +
                               $"{user.Edad},{user.Sexo},{user.Objetivo},{user.Actividad},{user.TipoDieta}";

                using (StreamWriter sw = new StreamWriter(rutaUsuarios, true))
                {
                    if (!archivoExiste)
                    {
                        sw.WriteLine("Cuenta,Password,Nombre,Peso,Altura,Edad,Sexo,Objetivo,Actividad,TipoDieta");
                    }
                    sw.WriteLine(linea);
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al guardar usuario: " + ex.Message); }
        }

        public List<Usuario> CargarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            if (!File.Exists(rutaUsuarios)) return lista;

            try
            {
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
            catch (Exception ex) { MessageBox.Show("Error al cargar usuarios: " + ex.Message); }
            return lista;
        }

        // ==========================================
        // MÉTODOS PARA ALIMENTOS (PRODUCTOS)
        // ==========================================
        public List<Alimento> CargarAlimentos()
        {
            List<Alimento> lista = new List<Alimento>();
            if (!File.Exists(rutaProductos)) return lista;

            try
            {
                string[] lineas = File.ReadAllLines(rutaProductos);
                for (int i = 1; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                    string[] datos = lineas[i].Split(',');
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
            catch (Exception ex) { MessageBox.Show("Error al cargar alimentos: " + ex.Message); }
            return lista;
        }

        // ==========================================
        // MÉTODOS PARA MENÚ DIARIO
        // ==========================================

        // Guarda un solo registro (Agregar)
        public void GuardarMenu(MenuDiario menu)
        {
            try
            {
                bool existe = File.Exists(rutaMenus);
                using (StreamWriter sw = new StreamWriter(rutaMenus, true))
                {
                    if (!existe)
                    {
                        sw.WriteLine("Usuario,Fecha,Tiempo,Alimento,Kcal,Prot,Carb,Grasa,Cant");
                    }
                    // Usamos comas para ser consistentes con el resto del sistema
                    sw.WriteLine($"{menu.UsuarioCuenta},{menu.Fecha:yyyy-MM-dd},{menu.TiempoComida},{menu.AlimentoNombre},{menu.Calorias},{menu.Proteinas},{menu.Carbohidratos},{menu.Grasas},{menu.Cantidad}");
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al guardar menú: " + ex.Message); }
        }

        // Sobrescribe todo el archivo (Para Eliminar o Editar)
        public void GuardarTodosLosMenus(List<MenuDiario> listaCompleta)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaMenus, false)) // false = sobrescribir
                {
                    sw.WriteLine("Usuario,Fecha,Tiempo,Alimento,Kcal,Prot,Carb,Grasa,Cant");
                    foreach (var m in listaCompleta)
                    {
                        sw.WriteLine($"{m.UsuarioCuenta},{m.Fecha:yyyy-MM-dd},{m.TiempoComida},{m.AlimentoNombre},{m.Calorias},{m.Proteinas},{m.Carbohidratos},{m.Grasas},{m.Cantidad}");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al actualizar el archivo de menús: " + ex.Message); }
        }

        public List<MenuDiario> CargarMenusUsuario(string cuenta)
        {
            List<MenuDiario> lista = new List<MenuDiario>();
            if (!File.Exists(rutaMenus)) return lista;

            try
            {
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
            catch (Exception ex) { MessageBox.Show("Error al cargar menús: " + ex.Message); }
            return lista;
        }

        // ==========================================
        // SEEDING (DATOS INICIALES)
        // ==========================================
        private void GenerarUsuariosIniciales()
        {
            string contenido = "Cuenta,Password,Nombre,Peso,Altura,Edad,Sexo,Objetivo,Actividad,TipoDieta\n" +
                "Angie,1234,Angie,88,1.58,38,Femenino,GanarMasa,Moderado,Baja en Carbohidratos\n" +
                "Jose,1111,Jose Maria,90,1.8,40,Masculino,PerderGrasa,Sedentario,Vegana\n" +
                "Sonia,1919,Sonia Z,56,1.59,20,Femenino,Mantener,Activo,Equilibrada";
            File.WriteAllText(rutaUsuarios, contenido);
        }

        private void GenerarProductosIniciales()
        {
            string contenido = "Id,Nombre,Proteinas,Carbohidratos,Grasas,Calorias,Unidad\n" +
                "1,Pechuga de Pollo,31,0,3.6,165,100g\n" +
                "2,Arroz Blanco,2.7,28,0.3,130,100g\n" +
                "3,Huevo,13,1.1,11,155,Unidad\n" +
                "18,Carne de Res magra,26,0,15,250,100g\n" +
                "19,Frijoles Negros,8.9,23.7,0.5,132,100g\n" +
                "32,Pescado Blanco,18,0,2,90,100g";
            File.WriteAllText(rutaProductos, contenido);
        }
    }
}