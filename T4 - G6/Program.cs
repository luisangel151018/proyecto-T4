using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Producto
{
    public int codigo;
    public string nombre;
    public double precio;
    public int cantidad;
    public double total;
}

class Program
{
    static Producto[] productos = new Producto[50];
    static int cantidadProductos = 0;

    static void Main()
    {
        int opcion = 0;

        while (opcion != 6)
        {
            Console.WriteLine("===== MENÚ =====");
            Console.WriteLine("1. Insertar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Buscar por código");
            Console.WriteLine("4. Modificar por código");
            Console.WriteLine("5. Eliminar por código");
            Console.WriteLine("6. Salir");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1) Insertar();
            else if (opcion == 2) Mostrar();
            else if (opcion == 3) Buscar();
            else if (opcion == 4) Modificar();
            else if (opcion == 5) Eliminar();
        }

        Console.WriteLine("Programa terminado.");
    }

   
    static void Insertar()
    {
        Producto PRODUC = new Producto();

        Console.Write("Código: ");
        PRODUC.codigo = int.Parse(Console.ReadLine());

        Console.Write("Nombre: ");
        PRODUC.nombre = Console.ReadLine();

        Console.Write("Cantidad: ");
        PRODUC.cantidad = int.Parse(Console.ReadLine());

        Console.Write("Precio: ");
        PRODUC.precio = double.Parse(Console.ReadLine());

        PRODUC.total = PRODUC.cantidad * PRODUC.precio;

        productos[cantidadProductos] = PRODUC;
        cantidadProductos++;

        Console.WriteLine("\nPRODUCTO INGRESADO CORRECTAMENTE");
    }

    static void Mostrar()
    {
        Console.WriteLine("==== LISTA DE PRODUCTOS ====");

        for (int i = 0; i < cantidadProductos; i++)
        {
            Console.WriteLine($"Código: {productos[i].codigo}, Nombre: {productos[i].nombre}, Cantidad: {productos[i].cantidad}, Precio: {productos[i].precio}, Total: {productos[i].total}");
        }

        Console.WriteLine();
    }

    static void Buscar()
    {
        Console.Write("Ingrese código a buscar: ");
        int buscado = int.Parse(Console.ReadLine());

        bool encontrado = false;

        for (int i = 0; i < cantidadProductos; i++)
        {
            if (productos[i].codigo == buscado)
            {
                Console.WriteLine($"Encontrado: {productos[i].nombre}, Total: {productos[i].total}");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("\nCODIGO NO EXISTENTE.");
        }
    }

    static void Modificar()
    {
        Console.Write("Código del producto a modificar: ");
        int cod = int.Parse(Console.ReadLine());

        bool existe = false;

        for (int i = 0; i < cantidadProductos; i++)
        {
            if (productos[i].codigo == cod)
            {
                existe = true;

                Console.Write("Nuevo nombre: ");
                productos[i].nombre = Console.ReadLine();

                Console.Write("Nueva cantidad: ");
                productos[i].cantidad = int.Parse(Console.ReadLine());

                Console.Write("Nuevo precio: ");
                productos[i].precio = double.Parse(Console.ReadLine());

                productos[i].total = productos[i].cantidad * productos[i].precio;

                Console.WriteLine("\nPRODUCTO MODIFICADO");
                break;
            }
        }

        if (!existe)
        {
            Console.WriteLine("\nCODIGO NO EXISTENTE.");
        }
    }

    static void Eliminar()
    {
        Console.Write("Código del producto a eliminar: ");
        int cod = int.Parse(Console.ReadLine());

        bool existe = false;

        for (int i = 0; i < cantidadProductos; i++)
        {
            if (productos[i].codigo == cod)
            {
                existe = true;

                for (int j = i; j < cantidadProductos - 1; j++)
                {
                    productos[j] = productos[j + 1];
                }

                cantidadProductos--;

                Console.WriteLine("\nPRODUCTO ELIMINADO");
                break;
            }
        }

        if (!existe)
        {
            Console.WriteLine("\nCODIGO NO EXISTENTE.");
        }
    }
}
