using CentroEntrenamientoSluggers.Dominio.Enumeraciones;

namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Representa un evento discreto programado en la línea de tiempo de la simulación.
/// </summary>
public sealed class Evento
{
    public double Tiempo { get; }
    public TipoEvento Tipo { get; }
    public int? NumeroJaula { get; }

    public Evento(double tiempo, TipoEvento tipo, int? numeroJaula = null)
    {
        Tiempo = tiempo;
        Tipo = tipo;
        NumeroJaula = numeroJaula;
    }
}

