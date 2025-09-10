using System.Globalization;
using TurnosApp.Domain;
using TurnosApp.Application;
using TurnosApp.Infrastructure;

var repo = new RepositorioEnMemoria();
var asignador = new AsignadorConDescanso();

Console.WriteLine("TurnosApp — IPS (Consola .NET 8)");
while (true)
{
    Console.WriteLine("\n1) Crear enfermera  2) Asignar turno  3) Listar  4) Reporte mensual  0) Salir");
    Console.Write("Opción: ");
    var op = Console.ReadLine();
    if (op == "0") break;

    try
    {
        switch (op)
        {
            case "1":
                Console.Write("Id (cédula): "); var id = Console.ReadLine()!;
                Console.Write("Nombre: "); var nom = Console.ReadLine()!;
                repo.Agregar(new Enfermera(id, nom));
                Console.WriteLine("OK");
                break;

            case "2":
                Console.Write("Id enfermera: "); var idE = Console.ReadLine()!;
                var e = repo.ObtenerPorId(idE) ?? throw new Exception("No existe");
                Console.Write("Fecha (yyyy-MM-dd): ");
                var fecha = DateTime.ParseExact(Console.ReadLine()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                Console.Write("Tipo (D=día/N=noche): ");
                var tipo = Console.ReadLine()!.Trim().ToUpperInvariant();
                Turno t = (tipo == "N") ? new TurnoNoche(fecha) : new TurnoDia(fecha);
                asignador.Asignar(e, t);
                Console.WriteLine("Turno asignado");
                break;

            case "3":
                foreach (var x in repo.Listar())
                {
                    Console.WriteLine($"[{x.Id}] {x.Nombre} - Turnos: {x.Turnos.Count}");
                }
                break;

            case "4":
                Console.Write("Año (yyyy): "); var y = int.Parse(Console.ReadLine()!);
                Console.Write("Mes (1-12): "); var m = int.Parse(Console.ReadLine()!);
                var gen = new GeneradorReporteMensual();
                var resumen = gen.Generar(repo.Listar(), y, m);
                foreach (var r in resumen)
                {
                    Console.WriteLine($"{r.EnfermeraNombre} ({r.EnfermeraId}) — Turnos: {r.CantidadTurnos}, Horas: {r.Horas}");
                }
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
