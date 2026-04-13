// See https://aka.ms/new-console-template for more information

Dictionary<int, Empleado> empleados = new Dictionary<int, Empleado>();

int opcion;

do
{
    Console.Clear();
    Console.WriteLine("Bienvenido a IPG ");
    Console.WriteLine("1. Agregar nuevo empleado");
    Console.WriteLine("2. Ver datos de empleado");
    Console.WriteLine("3. Salir");

    opcion = atajos.LeerEntero("Seleccione una opción:");

    switch (opcion)
    {
        case 1:
            int numeroID = atajos.LeerEntero("Ingrese ID del empleado:");

            if (empleados.ContainsKey(numeroID))
            {
                atajos.Mensaje("El empleado ya existe");
                break;
            }

            Empleado emp = new Empleado();
            emp.ID = numeroID;

            Console.Write("Ingrese nombre del empleado: ");
            emp.NombreDelEmpleado = Console.ReadLine();

            emp.Sueldo = atajos.LeerDouble("Ingrese sueldo:");

            empleados.Add(numeroID, emp);

            atajos.Mensaje("Empleado creado exitosamente");
            break;

        case 2:
            numeroID = atajos.LeerEntero("Ingrese ID del empleado:");

            if (empleados.ContainsKey(numeroID))
            {
                empleados[numeroID].MostrarInformacion();
            }
            else
            {
                atajos.Mensaje("Empleado no encontrado");
            }
            Console.ReadKey();
            break;

        case 3:
            atajos.Mensaje("Gracias por usar el sistema");
            break;

        default:
            atajos.Mensaje("Opción no válida");
            break;
    }

} while (opcion != 3);


class Empleado
{
    public int ID;
    public string NombreDelEmpleado;

    private double sueldo;
    private const double SueldoMinimo = 3500.00;

    public double Sueldo
    {
        get
        {
            if (sueldo > SueldoMinimo)
                return sueldo;
            else
                return -1;
        }
        set
        {
            sueldo = value;
        }
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Nombre: {NombreDelEmpleado}");

        if (Sueldo != -1)
            Console.WriteLine($"Sueldo: Q{Sueldo}");
        else
            Console.WriteLine("Salario inválido");
    }
}


class atajos
{
    public static void Mensaje(string mensaje)
    {
        Console.WriteLine(mensaje);
        Console.ReadKey();
    }

    public static int LeerEntero(string mensaje)
    {
        int valor;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(mensaje);

            if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                return valor;

            Console.WriteLine("Error: ingrese un número entero positivo");
            Console.ReadKey();
        }
    }

    public static double LeerDouble(string mensaje)
    {
        double valor;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(mensaje);

            if (double.TryParse(Console.ReadLine(), out valor) && valor > 0)
                return valor;

            Console.WriteLine("Error: ingrese un número válido positivo");
            Console.ReadKey();
        }
    }
}