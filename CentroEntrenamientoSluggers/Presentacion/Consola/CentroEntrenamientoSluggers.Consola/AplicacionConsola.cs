using CentroEntrenamientoSluggers.Aplicacion.Interfaces;
using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Consola;

/// <summary>
/// Coordina la ejecución de réplicas múltiples y la comparación entre el Modelo Base y el Escenario A.
/// </summary>
public sealed class AplicacionConsola
{
    private readonly IServicioExperimentoSimulacion _servicioExperimento;

    public AplicacionConsola(IServicioExperimentoSimulacion servicioExperimento)
    {
        _servicioExperimento = servicioExperimento ?? throw new ArgumentNullException(nameof(servicioExperimento));
    }

    public void Ejecutar(ConfiguracionSimulacion configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        var comparacion = _servicioExperimento.CompararEscenarios(configuracion);
        MostrarComparacion(comparacion);
    }

    private static void MostrarComparacion(ResultadoComparacionEscenarios comparacion)
    {
        var modeloBase = comparacion.ModeloBase;
        var escenarioA = comparacion.EscenarioA;

        Console.WriteLine("===========================================================================================================");
        Console.WriteLine("          CENTRO DE ENTRENAMIENTO SLUGGERS - COMPARACIÓN MODELO BASE VS ESCENARIO A (50 RÉPLICAS)          ");
        Console.WriteLine("===========================================================================================================");
        Console.WriteLine($"Réplicas por escenario : {modeloBase.CantidadReplicas}");
        Console.WriteLine($"Semilla inicial        : {modeloBase.SemillaInicial}");
        Console.WriteLine("Nivel de confianza     : 95 %");
        Console.WriteLine("-----------------------------------------------------------------------------------------------------------");
        Console.WriteLine(
            $"{"Indicador",-35} | {"Modelo Base (IC 95%)",-29} | {"Escenario A (IC 95%)",-29} | {"Dif. (A-Base)",13}");
        Console.WriteLine(
            "------------------------------------+-------------------------------+-------------------------------+--------------");

        for (int i = 0; i < modeloBase.Indicadores.Count; i++)
        {
            var indBase = modeloBase.Indicadores[i];
            var indA = escenarioA.Indicadores[i];
            double diferencia = indA.Promedio - indBase.Promedio;

            string etiqueta = $"{indBase.NombreIndicador} ({indBase.Unidad})";
            string textoBase = $"{indBase.Promedio,6:F2} [{indBase.LimiteInferior,6:F2}, {indBase.LimiteSuperior,6:F2}]";
            string textoA = $"{indA.Promedio,6:F2} [{indA.LimiteInferior,6:F2}, {indA.LimiteSuperior,6:F2}]";
            string textoDif = $"{diferencia:+0.00;-0.00;0.00}";

            Console.WriteLine(
                $"{etiqueta,-35} | {textoBase,-29} | {textoA,-29} | {textoDif,13}");
        }

        Console.WriteLine("===========================================================================================================");
    }
}
