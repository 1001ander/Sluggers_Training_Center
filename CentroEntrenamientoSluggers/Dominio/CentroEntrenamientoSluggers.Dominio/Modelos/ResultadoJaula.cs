namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Contiene los indicadores calculados para una jaula en una réplica.
/// </summary>
public sealed class ResultadoJaula
{
    public int NumeroJaula { get; init; }
    public int VelocidadMph { get; init; }
    public int ClientesAtendidos { get; init; }
    public double TiempoPromedioEsperaMinutos { get; init; }
    public double PorcentajeUtilizacion { get; init; }
}

