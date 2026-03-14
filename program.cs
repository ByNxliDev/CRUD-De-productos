using System;

namespace HelloWorld
{
    class Program
    {
        static List<string> Productos = new List<string>();

        static void Main(string[] args)
        {
            while (true)
            {
                inicio();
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

            int seleccion = int.Parse(Console.ReadLine());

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

            string producto = Console.ReadLine();
            Productos.Add(producto);

            Console.WriteLine("---------------------");
            Console.WriteLine($"Producto agregado: {producto} correctamente");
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

                    if (seleccion >= 0 && seleccion < Productos.Count)
                    {
                        Console.WriteLine($"Producto seleccionado: {Productos[seleccion]}");
                        Console.WriteLine("Escribe el nuevo nombre");

                        string nuevoNombre = Console.ReadLine();

                        Productos[seleccion] = nuevoNombre;

                        Console.WriteLine("Producto actualizado correctamente");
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
                    Console.WriteLine($"{i} - {Productos[i]}");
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
                    Console.WriteLine($"Producto seleccionado: {Productos[seleccion]}");
                    Productos.RemoveAt(seleccion);
                    Console.WriteLine("Producto eliminado correctamente");
                }
                else
                {
                        Console.WriteLine("No se pudo seleccionar");
                }
            }
            catch
            {
                Console.WriteLine("Producto no valido o incorrecto");
            }
        }

        static void salir()
        {
            Console.WriteLine("Saliendo del programa...");
            Environment.Exit(0);
        }
    }
}
