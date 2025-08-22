// aprendiendo estructura de datos
using System.Diagnostics.Contracts;

string[] dias_semana = {"Lunes", "martes", "miercoles", "jueves", "viernes", "sabado", "domingo" };
Console.WriteLine(dias_semana);
//recorrer toda la lista
for (int i = 0; i < dias_semana.Length; i++)
{
    Console.WriteLine($"el dia es: {i} - {dias_semana[i]}");
}

foreach (var aaa in dias_semana)
{

    Console.WriteLine($" foreach: {aaa}");
}
    Console.WriteLine($"solo un dato: {dias_semana[3]}");
//array vacio
int[] vacio = { };
// metodos en array
decimal[] precio = { 6.5m, 2.3m, 3.0m, 4.6m };
// ordenar ascendente
Array.Sort(precio);
Console.WriteLine($"ordenando {string.Join(",", precio)}");
Array.Reverse(precio);
Console.WriteLine($"ordenando {string.Join(",", precio)}");
//listas
List<decimal> notas = new List<decimal>();
foreach (var TV in notas)
{
    Console.WriteLine($"mis notas: {TV}");
}
notas.Add(6.8m);
notas.Add(4.4m);
notas.Add(5.0m);
Console.WriteLine($"\n mis notas {string.Join(",", notas)} \n ");
// promedio de notas
decimal promedio = notas.Average();
Console.WriteLine($" promedio : {promedio:F4}");
//diccionario
Dictionary<string, int> estudiantes = new Dictionary<string, int>();
// agregando datos
estudiantes["Julio"] = 16;
estudiantes["Lucia"] = 19;
estudiantes["Daniel"] = 19;
estudiantes["Mayckel"] = 5;
//recorrer todo el diccionario
foreach (var pen in estudiantes)
{
    Console.WriteLine($"estudiantes: {pen.Key} - {pen.Value}");
}
if (estudiantes.ContainsKey("Julio"))
{
    Console.WriteLine("si existe");
}
else
{
    Console.WriteLine("No existe");
}
estudiantes.Remove("Julio");
foreach (var pen in estudiantes)
{
    Console.WriteLine($"estudiantes: {pen.Key} - {pen.Value}");
}
Console.WriteLine("aaaaaaaaaaaaaaaaaaaaaaa");
estudiantes["Julio"] = 21;
foreach (var pen in estudiantes)
{
    Console.WriteLine($"estudiantes: {pen.Key} - {pen.Value}");
}
//
//
//
//
//
//
//
//
//
//
// creando un crood
List<Dictionary<string, object>> productos = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("Programa para productos");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. obtener todos los productos");
    Console.WriteLine("3. actualizar dato");
    Console.WriteLine("4. eliminar dato");
    Console.WriteLine("5. Salir");
    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a la seccion agregar producto");
        Console.WriteLine("Agregar nombre: ");
        string nombre = Console.ReadLine()!;
        Console.WriteLine("Agregar precio: ");
        decimal precio0 = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar cantidad: ");
        int cantidad = int.Parse(Console.ReadLine()!);
        var producto = new Dictionary<string, object>();
        producto["nombre"] = nombre;
        producto["precio0"] = precio0;
        producto["cantidad"] = cantidad;
        productos.Add(producto);
        Console.WriteLine("Producto agregado");
    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a la seccion obtener todos los productos");
        foreach (var plel in productos)
        {
        Console.WriteLine($"nombre: {plel["nombre"]} - precio: {plel["precio0"]} - cantidad: {plel["cantidad"]}");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("Bienvenido a la seccion actualizar dato");
    }
    else if (opcion == "4")
    {
        Console.WriteLine("Bienvenido a la seccion eliminar dato");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("Bye bye ma boy");

        break;
    }
    else
    {
        Console.WriteLine(" pues chaos chaos");
        break;
    }
}
