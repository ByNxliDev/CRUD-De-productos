using System;
using System.Text.Json;
using System.IO;

namespace CRUD
{
    class Program
    {

        class Producto
        {
            public int Precio { get; set; }
            public string Nombre { get; set; }

            
            public Producto() { }

            public Producto(int precio, string nombre)
            {
                Precio = precio;
                Nombre = nombre;
            }
        }

        static List<Producto> Productos = new List<Producto>();

        static void Main(string[] args)
        {
            CargarDatos();
            while (true)
            {
                inicio();
                GuardarDatos();
            }
        }

        static void inicio()
        {
            Console.WriteLine("----------------------");
            Console.WriteLine("--Realiza una accion--");
            Console.WriteLine("--1 Agregar productos--");
            Console.WriteLine("--2 Editar productos--");
            Console.WriteLine("--3 Ver productos--");
            Console.WriteLine("--4 Eliminar productos--");
            Console.WriteLine("----------------------");
            Console.WriteLine("--5 Salir--");
            Console.WriteLine("----------------------");

            int seleccion = int.TryParse(Console.ReadLine(), out int result) ? result : -1;

            switch (seleccion)
            {
                case 1:
                    agregarProducto();
                    break;

                case 2:
                    editarProducto();
                    break;

                case 3:
                    verProducto();
                    break;

                case 4:
                    eliminarProducto();
                    break;

                case 5:
                    salir();
                    break;

                default:
                    Console.WriteLine("Accion invalida");
                    break;
            }
        }

        static void agregarProducto()
        {
            Console.WriteLine("---------------------");
            Console.WriteLine("Agrega tu producto");

            string nombreProducto = Console.ReadLine();

            Console.WriteLine("---------------------");
            Console.WriteLine("Agrega un precio a tu producto");
            int precioProducto = int.Parse(Console.ReadLine());


            Productos.Add(new Producto(precioProducto, nombreProducto));

            Console.WriteLine("---------------------");
            Console.WriteLine("Producto agregado correctamente");
        }

        static void editarProducto()
        {
            if (Productos.Count == 0)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine("No hay productos, agrega un producto para editar");
                Console.WriteLine("---------------------");
            }
            else
            {
                Console.WriteLine("---------------------");
                Console.WriteLine("Selecciona un producto de la lista");
                verProducto();
                Console.WriteLine("Selecciona el numero indexado del producto");

                try
                {
                    int seleccion = int.Parse(Console.ReadLine());

                    Producto productoSeleccionado = Productos[seleccion];

                    if (seleccion >= 0 && seleccion < Productos.Count)
                    {
                        Console.WriteLine("Que deseas hacer");
                        Console.WriteLine("1- ¿Cambiar precio?");
                        Console.WriteLine("2- ¿Cambiar nombre?");

                        try
                        {
                            int opcion = int.Parse(Console.ReadLine());

                            switch (opcion)
                            {
                                case 1:
                                    Console.WriteLine("Ingresa el nuevo precio");
                                    int nuevoPrecio = int.Parse(Console.ReadLine());
                                    productoSeleccionado.Precio = nuevoPrecio;
                                    break;
                                case 2:
                                    Console.WriteLine("Ingresa el nuevo nombre del producto");
                                    string nuevoNombre = Console.ReadLine();
                                    productoSeleccionado.Nombre = nuevoNombre;
                                    break;
                                default:
                                    Console.WriteLine("Opcion invalida");
                                    break;
                            }
                        }
                        catch
                        {
                            Console.WriteLine("Ocurrio un error:");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No se pudo seleccionar");
                    }
                }
                catch
                {
                    Console.WriteLine("No se pudo seleccionar");
                }
            }
            Console.WriteLine("---------------------");
        }

        static void verProducto()
        {
            if (Productos.Count == 0)
            {
                Console.WriteLine("No hay productos disponibles, empeiza agregando uno.");
            }
            else
            {
                for (int i = 0; i < Productos.Count; i++)
                {
                    Console.WriteLine($"ID:{i} - {Productos[i].Nombre} - {Productos[i].Precio:C}");
                }
            }
        }

        static void eliminarProducto()
        {
            Console.WriteLine("Selecciona un producto para eliminar");
            verProducto();
            Console.WriteLine("Selecciona el numero indexado del producto");

            try
            {
                int seleccion = int.Parse(Console.ReadLine());


                if (seleccion >= 0 && seleccion < Productos.Count)
                { 
                    Productos.RemoveAt(seleccion);
                }
                else
                {
                    Console.WriteLine("No se pudo seleccionar");
                }
            }
            catch
            {
                Console.WriteLine("No se pudo seleccionar");
            }
        }

        static void salir()
        {
            Console.WriteLine("Saliendo del programa...");
            Environment.Exit(0);
        }

        static void GuardarDatos()
        {
            string jsonString = JsonSerializer.Serialize(Productos, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText("inventario.json", jsonString);

            Console.WriteLine("¡Datos guardados en el disco!");
        }

        static void CargarDatos()
        {
            if (File.Exists("inventario.json"))
            {
                string jsonString = File.ReadAllText("inventario.json");

                Productos = JsonSerializer.Deserialize<List<Producto>>(jsonString);

                Console.WriteLine("--- Datos cargados correctamente ---");
            }
        }
    }
}
