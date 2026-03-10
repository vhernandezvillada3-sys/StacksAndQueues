using StacksAndQueues.Backend;
using System.ComponentModel.Design;
var stack = new StackUsingArray<string>(5);
var option = string.Empty;

do 
{

    option = Menu();
    switch(option)
    {
        case "1":
            Console.Write("Ingrese un elemento para apilar: ");
            var element = Console.ReadLine() ?? string.Empty;
            stack.Push(element);
            Console.WriteLine($"Elemento '{element}' apilado.");
            break;
        case "2":
            try 
            {
                var poppedElement = stack.Pop();
                Console.WriteLine($"Elemento '{poppedElement}' desapilado.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "3":
            try 
            {
                var topElement = stack.Peek();
                Console.WriteLine($"Elemento en el tope: '{topElement}'.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "0":
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida. Por favor, seleccione una opción del menú.");
            break;
    }
} while (option != "0");

string Menu() 
{
    Console.WriteLine("1. Apilar");
    Console.WriteLine("2. Desapilar");
    Console.WriteLine("3. Ver tope");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");
    return Console.ReadLine() ?? string.Empty;
}
