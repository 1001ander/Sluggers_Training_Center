namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Agrupa los resultados de 50 o más réplicas del Modelo Base y del Escenario A para su comparación.
/// </summary>
public sealed class ResultadoComparacionEscenarios
{
    public ResultadoMultiplesReplicas ModeloBase { get; init; } = new();
    public ResultadoMultiplesReplicas EscenarioA { get; init; } = new();
}

