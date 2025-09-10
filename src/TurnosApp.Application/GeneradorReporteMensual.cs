using System;
using System.Collections.Generic;
using System.Linq;
using TurnosApp.Domain;

namespace TurnosApp.Application;

public record ResumenMensual(string EnfermeraId, string EnfermeraNombre, int CantidadTurnos, double Horas);

public class GeneradorReporteMensual
{
    public IEnumerable<ResumenMensual> Generar(IEnumerable<Enfermera> enfermeras, int year, int month)
    {
        foreach (var e in enfermeras)
        {
            var turnosMes = e.Turnos.Where(t => t.Inicio.Year == year && t.Inicio.Month == month);
            var horas = turnosMes.Sum(t => (t.Fin - t.Inicio).TotalHours);
            yield return new ResumenMensual(e.Id, e.Nombre, turnosMes.Count(), horas);
        }
    }
}
