namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Representa el resumen estadístico e intervalo de confianza al 95% de un indicador.
/// </summary>
public sealed class EstadisticaIndicador
{
    public string NombreIndicador { get; init; } = string.Empty;
    public string Unidad { get; init; } = string.Empty;
    public double Promedio { get; init; }
    public double DesviacionEstandar { get; init; }
    public double ErrorEstandar { get; init; }
    public double LimiteInferior { get; init; }
    public double LimiteSuperior { get; init; }
}

