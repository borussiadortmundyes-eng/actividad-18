// See https://aka.ms/new-console-template for more information

Dictionary<int, Producto> Productos = new Dictionary<int, Producto>();
Console.WriteLine("Bienvenido a Maxi despensa");
int opcion = 0;
int numeroID;


do
{
    Console.Clear();
    Console.WriteLine("bienvenido a Maxi despensa seleccione una opcion");
    Console.WriteLine("1. Crear un nuevo producto");
    Console.WriteLine("2. agragar a inventario");
    Console.WriteLine("3. Registrat venta");
    Console.WriteLine("4. Mostrar información del producto");
    Console.WriteLine("5. Salir");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            numeroID = atajos.Cuentaverificacionerror("ingrese ID del nuevo producto");
            if (Productos.ContainsKey(numeroID))
            {
                atajos.Mensaje("producto ya existente");

                break;
            }
            else
            {
                Producto P = new Producto();
                P.ID  = numeroID;
                Console.Write("Ingrese nombre del dueño del cuenta: "); P.NombreDelProducto = Console.ReadLine();
                P.existencia = atajos.Cuentaverificacionerror("ingrese el saldo inicial");
                Productos.Add(numeroID, (P));
            }
            atajos.Mensaje("Porducto creada exitosamente");
            break;
        case 2:
            numeroID = atajos.Cuentaverificacionerror("ingrese ID del nuevo producto");
            if (Productos.ContainsKey(numeroID))
            {
                Productos[numeroID].MostrarInformacion(); Console.ReadKey();
                Console.WriteLine("Ingrese el monto a agregar a existencia");
                double montoDeposito = atajos.Doubleverification("ingrese el monto a depositar");
                Productos[numeroID].Depositar(montoDeposito);
                atajos.Mensaje(" El ingreso fue hecho exitosamente");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada");
            }
            Console.ReadKey();
            break;
        case 3:
            numeroID = atajos.Cuentaverificacionerror("ingrese ID del nuevo producto");
            if (Productos.ContainsKey(numeroID))
            {
                Productos[numeroID].MostrarInformacion(); Console.ReadKey();
                Console.WriteLine("Ingrese el monto de la venta");
                double montoRetiro = atajos.Doubleverification("ingrese el monto a retirar");
                Productos[numeroID].Retirar(montoRetiro);
                Console.WriteLine("Retiro realizado exitosamente");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada");
            }
            Console.ReadKey();
            break;

        case 4:
            numeroID = atajos.Cuentaverificacionerror("ingrese ID del nuevo producto");
            if (Productos.ContainsKey(numeroID))
            {
                Productos[numeroID].MostrarInformacion();
            }
            else
            {
                atajos.Mensaje("Cuenta no encontrado");
            }
            Console.ReadKey();
            break;

        case 5:
            atajos.Mensaje("Gracias por visitar Maxi Despensa");
            break;
        default:
            atajos.Mensaje("Opcion no valida, por favor escoja una opcion del 1-5");
            break;

    }


} while (opcion != 5);
class Producto
{
    public int ID;
    public string NombreDelProducto;
    private double price;
    public double existencia;
    public double Price
    {
        get { return price; }
        set { if (price > 0) { price = value; } }
    }

    public void Depositar(double monto)
    {
        if (monto > 0)
        {
            existencia+= monto;
        }
        else
        {
            Console.WriteLine("El monto a agregar a existencia debe ser mayor que cero.");
        }
    }

    public void Retirar(double monto)
    {
        if (monto > 0 && existencia>= monto)
        {
            existencia -= monto;
        }
        else if (monto <= 0)
        {
            Console.WriteLine("El monto a retirar debe ser mayor que cero.");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente para realizar el retiro.");
        }
    }
    public void MostrarInformacion()
    {
        Console.WriteLine($"Número de Cuenta: {ID}");
        Console.WriteLine($"Nombre del Dueño: {NombreDelProducto}");
        if (existencia > 0)
        {
            Console.WriteLine($"le existencia es de {existencia}");
        }
        else
        {
            Console.WriteLine("Saldo: Saldo no disponible");
        }
    }
}
class atajos
{
    public static void Mensaje(string mensaje)
    {
        Console.WriteLine(mensaje);
        Console.ReadKey();
    }

    public static int Cuentaverificacionerror(string mensajedeseado)
    {
        int numeroCuenta;
        bool sies = false;
        do
        {
            Console.Clear();
            Console.WriteLine(mensajedeseado);

            sies = int.TryParse(Console.ReadLine(), out numeroCuenta) && numeroCuenta > 0;
            if (!sies)
            { Console.WriteLine("Error, el numero de cuenta debe  de ser numeros enteros y positivo"); }
            Console.ReadKey();
        } while (!sies);
        return numeroCuenta;
    }
    public static double Doubleverification(string mensajedeseado)
    {
        double numeroCuenta;
        bool sies = false;
        do
        {
            Console.Clear();
            Console.WriteLine(mensajedeseado);

            sies = double.TryParse(Console.ReadLine(), out numeroCuenta) && numeroCuenta > 0;
            if (!sies)
            { Console.WriteLine("Error el numero de cuenta debe  de ser numeros  positivo"); }
            Console.ReadKey();
        } while (!sies);
        return numeroCuenta;
    }

}


