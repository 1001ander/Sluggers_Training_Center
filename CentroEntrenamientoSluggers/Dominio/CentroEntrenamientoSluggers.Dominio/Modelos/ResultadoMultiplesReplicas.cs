namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Consolida los resultados estadísticos de múltiples réplicas independientes de la simulación.
/// </summary>
public sealed class ResultadoMultiplesReplicas
{
    public int CantidadReplicas { get; init; }
    public int SemillaInicial { get; init; }
    public IReadOnlyList<EstadisticaIndicador> Indicadores { get; init; } = Array.Empty<EstadisticaIndicador>();
    public IReadOnlyList<ResultadoSimulacion> ResultadosIndividuales { get; init; } = Array.Empty<ResultadoSimulacion>();
}

