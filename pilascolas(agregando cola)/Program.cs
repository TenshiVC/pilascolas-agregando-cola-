using System.Drawing;

namespace Arreglos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("pilas");

                Pilas pila = new Pilas(5);

                pila.Agregar("A");
                pila.Agregar("B");
                pila.Agregar("C");

                Console.WriteLine(pila.ObtenerDatos());

                pila.Agregar("D");
                Console.WriteLine("Agregando D");
                Console.WriteLine(pila.ObtenerDatos());

                Console.WriteLine("Eliminando D");
                pila.Eliminar();
                Console.WriteLine(pila.ObtenerDatos());

                Console.WriteLine("Eliminando C");
                pila.Eliminar();
                Console.WriteLine(pila.ObtenerDatos());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en pila: " + ex.Message);
            }
            try
            {
                Console.WriteLine("colas");

                Colas cola = new Colas(5);

                cola.Encolar("A");
                cola.Encolar("B");
                cola.Encolar("C");

                Console.WriteLine(cola.ObtenerDatos());

                cola.Desencolar();
                Console.WriteLine("Después de desencolar:");
                Console.WriteLine(cola.ObtenerDatos());

                cola.Encolar("D");
                cola.Encolar("E");

                Console.WriteLine("Cola final:");
                Console.WriteLine(cola.ObtenerDatos());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en cola: " + ex.Message);
            }
        }
    }
}