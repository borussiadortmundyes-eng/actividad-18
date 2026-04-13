
using static System.Runtime.InteropServices.JavaScript.JSType;

Dictionary<int, CuentaBancaria> Cuentas = new Dictionary<int, CuentaBancaria>();
Console.WriteLine("Bienvenido a Banco industrial");
int opcion = 0;
int numeroCuenta;


do
{
    Console.Clear();
    Console.WriteLine("bienvenido a Banco industrial seleccione una opcion");
    Console.WriteLine("1. Crear cuenta bancaria");
    Console.WriteLine("2. Depositar dinero");
    Console.WriteLine("3. Retirar dinero");
   Console.WriteLine("4. Mostrar información de la cuenta");
    Console.WriteLine("5. Salir");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
           numeroCuenta= atajos.Cuentaverificacionerror("ingrese numero de cuenta");
            if (Cuentas.ContainsKey(numeroCuenta))
            {
                atajos.Mensaje("Numero de cuenta ya existent");
                
                break;
            }else
            {
                CuentaBancaria P = new CuentaBancaria();
                P.NumerodeCuenta = numeroCuenta;
                Console.Write("Ingrese nombre del dueño del cuenta: "); P.NombreDelDueño = Console.ReadLine();
                 P.Saldo= atajos.Cuentaverificacionerror("ingrese el saldo inicial");
                Cuentas.Add(numeroCuenta, (P));
            }
            atajos.Mensaje("Cuenta creada exitosamente");
            break;
        case 2:
            numeroCuenta=atajos.Cuentaverificacionerror("ingrese numero de cuenta");
            if (Cuentas.ContainsKey(numeroCuenta))
            {
                Cuentas[numeroCuenta].MostrarInformacion();Console.ReadKey();
                Console.WriteLine("Ingrese el monto a depositar");
                double montoDeposito = atajos.Doubleverification("ingrese el monto a depositar");
                Cuentas[numeroCuenta].Depositar(montoDeposito);
                atajos.Mensaje("Depositado fue hecho exitosamente");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada");
            }
            Console.ReadKey();
            break;
        case 3:
            numeroCuenta=atajos.Cuentaverificacionerror("ingrese numero de cuenta");
            if (Cuentas.ContainsKey(numeroCuenta))
            {
                Cuentas[numeroCuenta].MostrarInformacion(); Console.ReadKey();
                Console.WriteLine("Ingrese el monto a retirar");
                double montoRetiro = atajos.Doubleverification("ingrese el monto a retirar");
                Cuentas[numeroCuenta].Retirar(montoRetiro);
                Console.WriteLine("Retiro realizado exitosamente");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada");
            }
            Console.ReadKey();
            break;
            
        case 4:
            numeroCuenta=atajos.Cuentaverificacionerror("ingrese numero de cuenta");
            if (Cuentas.ContainsKey(numeroCuenta))
            {
                Cuentas[numeroCuenta].MostrarInformacion();
            } 
            else
            {
                atajos.Mensaje("Cuenta no encontrado");
            } Console.ReadKey();
                break;
            
        case 5:
            atajos.Mensaje("Gracias por visitar Banco Industrial");
            break;
        default:
            atajos.Mensaje("Opcion no valida, por favor escoja una opcion del 1-5");
            break;

    }


} while (opcion!=5);
class CuentaBancaria
{
    public int NumerodeCuenta;
    public string NombreDelDueño;
    private double saldo;
    public double Saldo
    {
        get { return saldo; }
        set { saldo = value; }
    }

    public void Depositar(double monto)
    {
        if (monto > 0)
        {
            saldo += monto;
        }
        else
        {
            Console.WriteLine("El monto a depositar debe ser mayor que cero.");
        }
    }

    public void Retirar(double monto)
    {
        if (monto > 0 && saldo >= monto)
        {
            saldo -= monto;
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
        Console.WriteLine($"Número de Cuenta: {NumerodeCuenta}");
        Console.WriteLine($"Nombre del Dueño: {NombreDelDueño}");
        if (saldo > 0)
        {
            Console.WriteLine($"Saldo: Q{saldo}");
        }
        else
        {
            Console.WriteLine("Saldo: Saldo no disponible");
        }
    }
}
class atajos
{
    public static void Mensaje (string mensaje)
    {
        Console.WriteLine(mensaje);
        Console.ReadKey();
    }

    public static int Cuentaverificacionerror (string mensajedeseado)
    {
        int numeroCuenta;
        bool sies = false;
        do
        {
            Console.Clear();
            Console.WriteLine(mensajedeseado);

            sies = int.TryParse(Console.ReadLine(), out numeroCuenta)&& numeroCuenta>0;
            if (!sies)
            { Console.WriteLine("Error, el numero de cuenta debe  de ser numeros enteros y positivo"); }
            Console.ReadKey();
        } while (!sies);
        return numeroCuenta;
    }
    public static double Doubleverification (string mensajedeseado)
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

