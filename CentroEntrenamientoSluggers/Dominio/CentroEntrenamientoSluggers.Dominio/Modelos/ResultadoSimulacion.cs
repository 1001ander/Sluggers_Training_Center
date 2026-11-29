namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Contiene los resultados consolidados de una réplica de simulación.
/// </summary>
public sealed class ResultadoSimulacion
{
    public int SemillaUtilizada { get; init; }
    public double DuracionProgramadaMinutos { get; init; }
    public double DuracionRealMinutos { get; init; }
    public int TotalLlegadas { get; init; }
    public int TotalAtendidos { get; init; }
    public int TotalPerdidos { get; init; }
    public double PorcentajeDesercion { get; init; }
    public IReadOnlyList<ResultadoJaula> ResultadosPorJaula { get; init; } = Array.Empty<ResultadoJaula>();
}

