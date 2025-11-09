using System;

namespace PROPS_SEM12
{
    internal class Library
    {
        string[] nombres = new string[0];
        decimal[] precios = new decimal[0];
        int pos = 0;

        public void registr()
        {
            string name;
            decimal price;

            while (true)
            {
                Console.Write("\nIngrese el nombre del libro: ");
                name = Console.ReadLine().Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("ERROR: El nombre no puede estar vacío.\n");
                    continue;
                }

                if (Array.Exists(nombres, n => n != null && n.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("ERROR: El libro ya existe.\n");
                    continue;
                }

                break;
            }

            while (true)
            {
                Console.Write("Ingrese el precio del libro: ");

                if (decimal.TryParse(Console.ReadLine(), out price) && price >= 0 && price <= 1000)
                    break;
                else
                    Console.WriteLine("ERROR: Ingrese un precio válido (0 a 1000).\n");
            }

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);
            nombres[pos] = name;
            precios[pos] = price;
            pos++;

            Console.WriteLine("\nLibro registrado con éxito!");
        }

        public void show()
        {
            Console.WriteLine("\nLISTA DE LIBROS");
            Console.WriteLine("POS\tNOMBRE\t\tPRECIO");

            for (int i = 0; i < nombres.Length; i++)
                Console.WriteLine(i + "\t" + nombres[i] + "\t\tS/. " + precios[i]);
        }

        public void mod()
        {
            Console.Write("\nIngrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine().Trim();

            int indice = Array.IndexOf(nombres, buscar);
            if (indice == -1)
            {
                Console.WriteLine("\nERROR: El libro no existe.");
                return;
            }

            string nuevoNombre;
            decimal nuevoPrecio;

            while (true)
            {
                Console.Write("Nuevo nombre: ");
                nuevoNombre = Console.ReadLine().Trim();

                if (string.IsNullOrWhiteSpace(nuevoNombre))
                {
                    Console.WriteLine("ERROR: El nombre no puede estar vacío.\n");
                    continue;
                }

                if (Array.Exists(nombres, n => n != null && n.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase) && n != nombres[indice]))
                {
                    Console.WriteLine("ERROR: Ya existe otro libro con ese nombre.\n");
                    continue;
                }

                break;
            }

            while (true)
            {
                Console.Write("Nuevo precio: ");
                if (decimal.TryParse(Console.ReadLine(), out nuevoPrecio) && nuevoPrecio >= 0 && nuevoPrecio <= 1000)
                    break;
                else
                    Console.WriteLine("ERROR: Precio inválido.\n");
            }

            nombres[indice] = nuevoNombre;
            precios[indice] = nuevoPrecio;

            Console.WriteLine("\nLibro modificado correctamente!");
        }

        public void delete()
        {
            Console.Write("\nIngrese el nombre del libro que desea eliminar: ");
            string del = Console.ReadLine().Trim();

            int indice = Array.IndexOf(nombres, del);
            if (indice == -1)
            {
                Console.WriteLine("\nERROR: El libro no existe.");
                return;
            }

            for (int j = indice; j < nombres.Length - 1; j++)
            {
                nombres[j] = nombres[j + 1];
                precios[j] = precios[j + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);
            pos--;

            Console.WriteLine("\nLibro eliminado correctamente!");
        }
    }
}
