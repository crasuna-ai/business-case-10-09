using System;
using TurnosApp.Domain;
using TurnosApp.Application;
using Xunit;

namespace TurnosApp.Tests;

public class AsignadorTests
{
    [Fact]
    public void NoPermiteAsignarDiaPosteriorATurnoNocturno()
    {
        var e = new Enfermera("1", "Ana");
        var asignador = new AsignadorConDescanso();
        var noche = new TurnoNoche(new DateTime(2025, 9, 1));
        asignador.Asignar(e, noche);

        var intento = new TurnoDia(new DateTime(2025, 9, 2));
        Assert.Throws<InvalidOperationException>(() => asignador.Asignar(e, intento));
    }

    [Fact]
    public void DetectaChoqueDeTurnos()
    {
        var e = new Enfermera("2", "Bea");
        var asignador = new AsignadorConDescanso();
        var d1 = new TurnoDia(new DateTime(2025, 9, 1));
        asignador.Asignar(e, d1);

        var d2 = new TurnoDia(new DateTime(2025, 9, 1));
        Assert.Throws<InvalidOperationException>(() => asignador.Asignar(e, d2));
    }

    [Fact]
    public void CreaTurnoValido()
    {
        var e = new Enfermera("3", "Carla");
        var asignador = new AsignadorConDescanso();
        var d = new TurnoDia(new DateTime(2025, 9, 3));
        asignador.Asignar(e, d);

        Assert.Single(e.Turnos);
        Assert.Equal(7, d.Inicio.Hour);
        Assert.Equal(19, d.Fin.Hour);
    }
}
