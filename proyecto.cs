using System;
using System.Collections.Generic;

// Clase que representa un producto en el inventario
public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

class Program
{
    // Lista que almacena todos los productos del inventario
    static List<Product> inventory = new List<Product>();

    // Método principal que ejecuta el menú de opciones
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\nSistema de Gestión de Inventario");
            Console.WriteLine("1. Añadir nuevo producto");
            Console.WriteLine("2. Actualizar stock");
            Console.WriteLine("3. Ver todos los productos");
            Console.WriteLine("4. Eliminar producto");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    UpdateStock();
                    break;
                case "3":
                    ViewProducts();
                    break;
                case "4":
                    DeleteProduct();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    break;
            }
        }
    }

    // Método para añadir un nuevo producto al inventario
    static void AddProduct()
    {
        Console.Write("Nombre del producto: ");
        string name = Console.ReadLine();
        Console.Write("Precio: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.Write("Cantidad de stock: ");
        int stock = int.Parse(Console.ReadLine());

        inventory.Add(new Product { Name = name, Price = price, Stock = stock });
        Console.WriteLine("Producto añadido.");
    }

    // Método para actualizar el stock de un producto existente
    static void UpdateStock()
    {
        Console.Write("Nombre del producto: ");
        string name = Console.ReadLine();
        Product product = inventory.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (product == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }
        Console.Write("Cantidad a añadir (positivo) o restar (negativo): ");
        int change = int.Parse(Console.ReadLine());
        product.Stock += change;
        Console.WriteLine("Stock actualizado.");
    }

    // Método para mostrar todos los productos y sus detalles
    static void ViewProducts()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("No hay productos en el inventario.");
            return;
        }
        foreach (var product in inventory)
        {
            Console.WriteLine($"Nombre: {product.Name}, Precio: {product.Price:C}, Stock: {product.Stock}");
        }
    }

    // Método para eliminar un producto del inventario
    static void DeleteProduct()
    {
        Console.Write("Nombre del producto a eliminar: ");
        string name = Console.ReadLine();
        Product product = inventory.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (product == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }
        inventory.Remove(product);
        Console.WriteLine("Producto eliminado.");
    }
}
