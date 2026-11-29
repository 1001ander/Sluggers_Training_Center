namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Contiene los parámetros configurables de la simulación.
/// </summary>
public sealed class ConfiguracionSimulacion
{
    public double DuracionMinutos { get; init; } = 360.0;
    public double TiempoMedioEntreLlegadasMinutos { get; init; } = 6.0;
    public double TiempoServicioMinimoMinutos { get; init; } = 12.0;
    public double TiempoServicioModaMinutos { get; init; } = 15.0;
    public double TiempoServicioMaximoMinutos { get; init; } = 20.0;
    public int UmbralAbandonoFila { get; init; } = 5;
    public int Semilla { get; init; } = 12345;
}

