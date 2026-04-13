// See https://aka.ms/new-console-template for more information
Dictionary<int, Estudiante> estudiante = new Dictionary<int, Estudiante>();
Console.WriteLine("Bienvenido a UDEO");
int opcion = 0;
int IDestudiante;


do
{
    Console.Clear();
    Console.WriteLine("bienvenido a UDEO seleccione una opcion");
    Console.WriteLine("1. agreagar estudiante");
    Console.WriteLine("2. Mostrar información de la cuenta");
    Console.WriteLine("3. Salir");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            IDestudiante =atajos.Cuentaverificacionerror ("ingrese Id del estudiante");
            if (estudiante.ContainsKey(IDestudiante))
            {
                atajos.Mensaje("Id existenten");

                break;
            }
            else
            {
                Estudiante P = new Estudiante();
                P.NumerodeEstudiante = IDestudiante;
                Console.Write("Ingrese nombre del dueño del cuenta: "); P.NombreDelEstudiante = Console.ReadLine();
                P.Edad = atajos.Cuentaverificacionerror("Ingrese la edad del estudiante");
                estudiante.Add(IDestudiante, (P));
            }
            atajos.Mensaje("Cuenta creada exitosamente");
            break;
        case 2:
            IDestudiante = atajos.Cuentaverificacionerror("ingrese Id del estudiante");
            if (estudiante.ContainsKey(IDestudiante))
            {
                estudiante[IDestudiante].MostrarInformacion();
            }
            else
            {
                atajos.Mensaje("Estudiante no encontrado");
            }
            Console.ReadKey();
            break;

        case 3:
            atajos.Mensaje("Gracias por visitar UDEO");
            break;
        default:
            atajos.Mensaje("Opcion no valida, por favor escoja una opcion del 1-5");
            break;

    }


} while (opcion != 3);

class Estudiante
{
    public int NumerodeEstudiante;
    public string NombreDelEstudiante;
    private int edad;
    public int Edad
    {
        get { return edad; }
        set { edad = value; }
    }

    public void Edadverificar(int eDad)
    {
        if (eDad > 0)
        {
            edad = eDad;
        }
        else
        {
            Console.WriteLine("la edad no es valida");
        }
    }


    public void MostrarInformacion()
    {
        Console.WriteLine($"Id del estudiante: {NumerodeEstudiante}");
        Console.WriteLine($"Nombre del estudiante: {NombreDelEstudiante}");
        Console.WriteLine($"La edad es : {edad}");


    } }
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
                { Console.WriteLine("Error, el ID debe  de ser numeros enteros y positivo"); }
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

