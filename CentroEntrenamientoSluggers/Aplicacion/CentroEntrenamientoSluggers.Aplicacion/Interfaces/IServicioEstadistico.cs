using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Aplicacion.Interfaces;

/// <summary>
/// Define el cálculo de estadísticas descriptivas e intervalos de confianza al 95%.
/// </summary>
public interface IServicioEstadistico
{
    EstadisticaIndicador CalcularEstadistica(string nombreIndicador, string unidad, IReadOnlyList<double> valores);
}

