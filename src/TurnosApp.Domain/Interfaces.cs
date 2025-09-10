using System.Collections.Generic;

namespace TurnosApp.Domain;

public interface IAsignadorTurnos
{
    void Asignar(Enfermera enfermera, Turno turno);
}

public interface IRepositorioEnfermeras
{
    void Agregar(Enfermera e);
    Enfermera? ObtenerPorId(string id);
    IEnumerable<Enfermera> Listar();
}
