using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Aplicacion.Interfaces;

/// <summary>
/// Coordina la ejecución de múltiples réplicas independientes de la simulación.
/// </summary>
public interface IServicioExperimentoSimulacion
{
    ResultadoMultiplesReplicas EjecutarReplicas(ConfiguracionSimulacion configuracion);
    ResultadoComparacionEscenarios CompararEscenarios(ConfiguracionSimulacion configuracionBase);
}

