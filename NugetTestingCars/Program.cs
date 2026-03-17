// See https://aka.ms/new-console-template for more information
using NugetCarsAPD;
Console.WriteLine("Mis coches de Nuget");
Garaje g = new Garaje();
List<Coche> cars = g.GetCoches();
foreach (Coche c in cars)
{
    Console.WriteLine(c.Marca +" "+ c.Modelo);
}
Console.WriteLine("Fin del programa");