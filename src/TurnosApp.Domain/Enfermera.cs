using System;
using System.Collections.Generic;
using System.Linq;

namespace TurnosApp.Domain;

public class Enfermera
{
    public string Id { get; }
    public string Nombre { get; private set; }
    private readonly List<Turno> _turnos = new();

    public IReadOnlyCollection<Turno> Turnos => _turnos.AsReadOnly();

    public Enfermera(string id, string nombre)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id requerido");
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre requerido");
        Id = id;
        Nombre = nombre;
    }

    public void Renombrar(string nuevoNombre)
    {
        if (string.IsNullOrWhiteSpace(nuevoNombre)) throw new ArgumentException("Nombre requerido");
        Nombre = nuevoNombre;
    }

    public void AsignarTurno(Turno turno)
    {
        if (_turnos.Any(t => t.ChocaCon(turno)))
            throw new InvalidOperationException("Choque de turnos");
        _turnos.Add(turno);
    }
}
