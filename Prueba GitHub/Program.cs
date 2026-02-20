Console.WriteLine("seleccione la opcion a realizar");
Console.WriteLine("1. Ir a comer \r\n 2. Ir a tomar \r\n 3. Salir");
int opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
    case 1:
        Console.Write("Que quiere ir a comer?: ");
        string comida = Console.ReadLine();
        if (comida == "burger")
            Console.WriteLine("Puede comer");
        else if (comida == "pizza")
            Console.WriteLine("Podria ir a comer");
        else
            Console.WriteLine("No puede comer nada");
        break;

    case 2:
        Console.Write("Que quiere tomar?: ");
        string agua = Console.ReadLine();
        if (agua == "agua")
            Console.WriteLine("Puede tomar");
        else if (agua == "coca")
            Console.WriteLine("Eso no es sano");
        else
            Console.WriteLine("No puede tomar eso");
        break;

    case 3:
        Console.WriteLine("Saliendo...");
        break;

    default:
        Console.WriteLine("Opción inválida");
        break;

        
}    

