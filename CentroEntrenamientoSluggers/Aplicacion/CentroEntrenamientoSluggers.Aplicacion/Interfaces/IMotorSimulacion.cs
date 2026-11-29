using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Aplicacion.Interfaces;

/// <summary>
/// Define el contrato del motor de simulación de eventos discretos.
/// </summary>
public interface IMotorSimulacion
{
    ResultadoSimulacion Ejecutar(ConfiguracionSimulacion configuracion);
}

