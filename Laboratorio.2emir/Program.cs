
using System;

namespace Inventario.Lab
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Program.cs — Laboratorio 03: validación del producto y menú inicial
            // Las instrucciones se ejecutan de arriba hacia abajo.

            // Paso 3 — Menú repetitivo con do-while
            string opcion;
            int contadorProductos = 0; // contador de productos registro 

            do
            {
                Console.WriteLine();
                Console.WriteLine("=== MENÚ INVENTARIO ===");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Listar productos");
                Console.WriteLine("3. Salir");
                Console.Write("Elige una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":

                        Console.WriteLine("=== Registro de producto ===");

                        // Paso 1 — Capturar y validar los datos con TryParse
                        Console.Write("Código del producto: ");
                        bool codigoOk = int.TryParse(Console.ReadLine(), out int codigo);

                        if (!codigoOk || codigo <= 0)
                        {
                            Console.WriteLine("Error: el código debe ser un número entero mayor que cero.");
                            break;
                        }
                        Console.Write("Nombre del producto: ");
                        string nombre = Console.ReadLine();

                        if (nombre == "")
                        {
                            Console.WriteLine("Error: el nombre del producto no puede estar vacío.");
                            break;
                        }

                        Console.Write("Precio unitario (Q): ");
                        bool precioOk = decimal.TryParse(Console.ReadLine(), out decimal precio);
                        if (!precioOk || precio <= 0)
                        {
                            Console.WriteLine("Error: el precio debe ser un número mayor que cero.");
                            break;
                        }

                        Console.Write("Cantidad en existencia: ");
                        bool cantOk = int.TryParse(Console.ReadLine(), out int cantidad);
                        if (!cantOk || cantidad < 0)
                        {
                            Console.WriteLine("Error: la cantidad debe ser un entero no negativo.");
                            break;
                        }

                        Console.WriteLine("Producto válido. ¡Datos aceptados!");

                        // Paso 2 — Clasificar el stock con if / else if / else
                        string estado;
                        if (cantidad == 0)
                            estado = "AGOTADO";
                        else if (cantidad < 10)
                            estado = "STOCK BAJO";
                        else
                            estado = "DISPONIBLE";

                        decimal valorTotal = precio * cantidad;


                        int faltante = 0;

                        if (cantidad < 50)
                        {
                            faltante = 50 - cantidad;
                        }

                        Console.WriteLine();
                        Console.WriteLine("--- Ficha del producto ---");
                        Console.WriteLine($"Código   : {codigo}");
                        Console.WriteLine($"Producto : {nombre}");
                        Console.WriteLine($"Precio   : Q {precio:N2}");
                        Console.WriteLine($"Cantidad : {cantidad}");
                        Console.WriteLine($"Estado   : {estado}");
                        Console.WriteLine($"Valor en inventario: Q {valorTotal:N2}");
                        Console.WriteLine($"Faltante para stock objetivo (50): {faltante}");

                        contadorProductos++;

                        Console.WriteLine($"Total de productos agregados: {contadorProductos}");

                        Console.WriteLine();
                        Console.WriteLine("Proyección del stock:");

                        for (int dia = 1; dia <= 5; dia++)
                        {
                            Console.WriteLine($"Día {dia}: {cantidad}");
                        }

                        break;

                    case "2":
                        Console.WriteLine($"→ Total de productos registrados: {contadorProductos}");
                        break;

                    case "3":
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != "3");

            // Paso 4 — Probar errores: ejecuta de nuevo con precio "abc",
            // precio 0 o cantidad negativa y confirma que el programa NO se cae.
        }
    }
}
