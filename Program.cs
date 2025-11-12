using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ejercicio_de_la_t3
{
    class Producto
    {
        public string nombre;
        public int cantidadVendida;
        public double precioUnitario;
        public double total;
        public void CalcularTotal()
        {
            total = cantidadVendida * precioUnitario;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto[] productos = new Producto[5];
            int cantidadRegistrada = 0;
            int opcion;
            bool datosRegistrados = false;
            do
            {
                Console.WriteLine("\n*** MENÚ DE VENTAS ***");
                Console.WriteLine("1. Registrar productos");
                Console.WriteLine("2. Listar productos y total general");
                Console.WriteLine("3. Buscar producto por nombre");
                Console.WriteLine("4. Modificar precio de un producto");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("\n¿Cuántos productos desea registrar? (máximo 5): ");
                        cantidadRegistrada = int.Parse(Console.ReadLine());

                        if (cantidadRegistrada < 1 || cantidadRegistrada > 5)
                        {
                            Console.WriteLine("Cantidad inválida. Debe ser entre 1 y 5.");
                            break;
                        }

                        for (int i = 0; i < cantidadRegistrada; i++)
                        {
                            productos[i] = new Producto();
                            Console.WriteLine("\nProducto " + (i + 1) + ":");
                            Console.Write("Nombre: ");
                            productos[i].nombre = Console.ReadLine();
                            Console.Write("Cantidad vendida: ");
                            productos[i].cantidadVendida = int.Parse(Console.ReadLine());
                            Console.Write("Precio unitario: ");
                            productos[i].precioUnitario = double.Parse(Console.ReadLine());
                            productos[i].CalcularTotal();
                        }
                        datosRegistrados = true;
                        break;

                    case 2:
                        if (!datosRegistrados)
                        {
                            Console.WriteLine("Primero debe registrar los productos.");
                            break;
                        }

                        double totalGeneral = 0;
                        Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
                        for (int i = 0; i < cantidadRegistrada; i++)
                        {
                            Console.WriteLine("Producto: " + productos[i].nombre +
                                              ", Cantidad: " + productos[i].cantidadVendida +
                                              ", Precio: " + productos[i].precioUnitario +
                                              ", Subtotal: " + productos[i].total);
                            totalGeneral += productos[i].total;
                        }
                        Console.WriteLine("\nTOTAL DE PRODUCTOS REGISTRADOS: " + cantidadRegistrada);
                        Console.WriteLine("TOTAL GENERAL DE LA VENTA: " + totalGeneral);
                        break;

                    case 3:

                        if (!datosRegistrados)
                        {
                            Console.WriteLine("Primero debe registrar los productos.");
                            break;
                        }

                        Console.Write("\nIngrese el nombre del producto a buscar: ");
                        string buscarNombre = Console.ReadLine();
                        bool encontrado = false;

                        for (int i = 0; i < cantidadRegistrada; i++)
                        {
                            if (productos[i].nombre.ToUpper() == buscarNombre.ToUpper())
                            {
                                Console.WriteLine("Producto encontrado: " + productos[i].nombre +
                                                  ", Precio: " + productos[i].precioUnitario +
                                                  ", Cantidad: " + productos[i].cantidadVendida +
                                                  ", Total: " + productos[i].total);
                                encontrado = true;
                                break;
                            }
                        }
                        if (!encontrado)
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                        break;
                    case 4:
                        if (!datosRegistrados)
                        {
                            Console.WriteLine("Primero debe registrar los productos.");
                            break;
                        }
                        Console.Write("\nIngrese el nombre del producto para modificar el precio: ");
                        string nombreModificar = Console.ReadLine();
                        bool modificado = false;

                        for (int i = 0; i < cantidadRegistrada; i++)
                        {
                            if (productos[i].nombre.ToUpper() == nombreModificar.ToUpper())
                            {
                                Console.Write("Nuevo precio unitario: ");
                                productos[i].precioUnitario = double.Parse(Console.ReadLine());
                                productos[i].CalcularTotal();
                                Console.WriteLine("Precio actualizado correctamente.");
                                modificado = true;
                                break;
                            }
                        }
                        if (!modificado)
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                        break;
                    case 5:
                        Console.WriteLine("Saliendo. Gracias por su compra");
                        break;
                    default:
                        Console.WriteLine("ERROR. vuelve a intentarlo");
                        break;

                }
            } while (opcion != 5);
        }
    }
}