using System;
using System.Linq;
using TurnosApp.Domain;

namespace TurnosApp.Application;

public class AsignadorConDescanso : IAsignadorTurnos
{
    public void Asignar(Enfermera enf, Turno turno)
    {
        var ultimo = enf.Turnos.OrderByDescending(t => t.Fin).FirstOrDefault();
        if (ultimo != null && ultimo.EsNocturno && turno.Inicio.Date == ultimo.Fin.Date)
            throw new InvalidOperationException("Debe descansar un día tras turno nocturno");

        enf.AsignarTurno(turno);
    }
}
