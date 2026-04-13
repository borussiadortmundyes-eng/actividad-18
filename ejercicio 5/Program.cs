

Dictionary<string, Usuario> usuarios = new Dictionary<string, Usuario>();

int opcion;

do
{
Console.Clear();
Console.WriteLine("Sistema de Usuarios");
Console.WriteLine("1. Crear usuario");
Console.WriteLine("2. Ver usuario");
Console.WriteLine("3. Salir");

opcion = atajos.LeerEntero("Seleccione una opción:");

switch (opcion)
{
case 1:
Console.Write("Ingrese nombre de usuario: ");
string nombre = Console.ReadLine();

if (usuarios.ContainsKey(nombre))
{
atajos.Mensaje("El usuario ya existe");
break;
}

Usuario u = new Usuario();
u.Nombre = nombre;

Console.Write("Ingrese contraseña: ");
u.Contraseña = Console.ReadLine();

usuarios.Add(nombre, u);

atajos.Mensaje("Usuario creado exitosamente");
break;

case 2:
Console.Write("Ingrese nombre de usuario: ");
nombre = Console.ReadLine();

if (usuarios.ContainsKey(nombre))
{
usuarios[nombre].MostrarInformacion();
}
else
{
atajos.Mensaje("Usuario no encontrado");
}
Console.ReadKey();
break;

case 3:
atajos.Mensaje("Saliendo del sistema...");
break;

default:
atajos.Mensaje("Opción no válida");
break;
}

} while (opcion != 3);


class Usuario
{
    public string Nombre;

    private string contraseña;
    private const int longitudMinima = 8;

    public string Contraseña
    {
        get
        {
            if (!string.IsNullOrEmpty(contraseña) && contraseña.Length >= longitudMinima)
                return "****";
            else
                return "Contraseña insegura";
        }
        set
        {
            contraseña = value;
        }
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Usuario: {Nombre}");
        Console.WriteLine($"Contraseña: {Contraseña}");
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

            Console.WriteLine("Error: ingrese un número válido");
            Console.ReadKey();
        }
    }
};
