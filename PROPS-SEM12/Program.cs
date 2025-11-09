using System;

namespace PROPS_SEM12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string keep;
            Library l = new Library();
            do
            {
                Console.Clear();
                Console.WriteLine("Bienvenido al sistema de admin. de libros\n");
                Console.WriteLine("---------MENU DE OPCIONES---------");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("5. Salir");

                int opc;


                while (true)
                {
                    Console.WriteLine("Ingrese una opcion: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else Console.WriteLine("Ingrese una opcion valida!\n");
                }
                switch (opc)
                {
                    case 0: return;
                    case 1: l.registr(); break;
                    case 2: l.show(); break;
                    case 3: l.mod(); break;
                    case 4: l.delete(); break;
                }

                while (true)
                {
                    Console.WriteLine("Desea continuar?[S/N]");
                    keep = Console.ReadLine();
                    if (keep == "s" || keep == "n") break;
                    else Console.WriteLine("Unicamente 's' o 'n'\n");
                }
            } while (keep == "s");
        }
    }
}
