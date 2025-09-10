using System;

namespace TurnosApp.Domain;

public abstract class Turno
{
    public DateTime Inicio { get; }
    public DateTime Fin { get; }

    protected Turno(DateTime inicio, DateTime fin)
    {
        if (fin <= inicio) throw new ArgumentException("Turno inválido");
        Inicio = inicio;
        Fin = fin;
    }

    public bool EsNocturno => Inicio.Hour == 19 && Fin.Hour == 7;
    public bool ChocaCon(Turno otro) => !(Fin <= otro.Inicio || otro.Fin <= Inicio);
}

public sealed class TurnoDia : Turno
{
    public TurnoDia(DateTime fecha) : base(
        new DateTime(fecha.Year, fecha.Month, fecha.Day, 7, 0, 0),
        new DateTime(fecha.Year, fecha.Month, fecha.Day, 19, 0, 0))
    { }
}

public sealed class TurnoNoche : Turno
{
    public TurnoNoche(DateTime fecha) : base(
        new DateTime(fecha.Year, fecha.Month, fecha.Day, 19, 0, 0),
        new DateTime(fecha.Year, fecha.Month, fecha.Day, 7, 0, 0).AddDays(1))
    { }
}
