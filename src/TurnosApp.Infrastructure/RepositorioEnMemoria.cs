using System.Collections.Generic;
using System.Linq;
using TurnosApp.Domain;

namespace TurnosApp.Infrastructure;

public class RepositorioEnMemoria : IRepositorioEnfermeras
{
    private readonly Dictionary<string, Enfermera> _db = new();

    public void Agregar(Enfermera e) => _db[e.Id] = e;

    public Enfermera? ObtenerPorId(string id) => _db.TryGetValue(id, out var e) ? e : null;

    public IEnumerable<Enfermera> Listar() => _db.Values.ToList();
}
