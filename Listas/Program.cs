using System;
using System.Collections.Generic;

namespace Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // ----- PILA -----
                Console.WriteLine("=== PILA (List) ===");
                Pila pila = new Pila();

                pila.Agregar("A");
                pila.Agregar("B");
                pila.Agregar("C");
                pila.Agregar("D");
                pila.Agregar("E");

                Imprimir(pila);
                pila.Eliminar();
                Imprimir(pila);
                pila.Eliminar();
                Imprimir(pila);

                // ----- COLA -----
                Console.WriteLine("\n=== COLA (List) ===");
                Cola cola = new Cola();

                cola.Agregar("A");
                cola.Agregar("B");
                cola.Agregar("C");
                cola.Agregar("D");
                cola.Agregar("E");

                Imprimir(cola);
                cola.Eliminar();
                Imprimir(cola);
                cola.Eliminar();
                Imprimir(cola);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }

        static void Imprimir(Pila pila)
        {
            Console.WriteLine("Mostrando contenido de la pila:");
            Console.WriteLine(pila.ObtenerDatos());
        }

        static void Imprimir(Cola cola)
        {
            Console.WriteLine("Mostrando contenido de la cola:");
            Console.WriteLine(cola.ObtenerDatos());
        }
    }
}
