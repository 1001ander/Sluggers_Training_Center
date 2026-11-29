using CentroEntrenamientoSluggers.Aplicacion.Interfaces;
using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Consola;

/// <summary>
/// Coordina la ejecución de la simulación y la presentación de resultados en consola.
/// </summary>
public sealed class AplicacionConsola
{
    private readonly IMotorSimulacion _motorSimulacion;

    public AplicacionConsola(IMotorSimulacion motorSimulacion)
    {
        _motorSimulacion = motorSimulacion ?? throw new ArgumentNullException(nameof(motorSimulacion));
    }

    public void Ejecutar(ConfiguracionSimulacion configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        var resultado = _motorSimulacion.Ejecutar(configuracion);
        MostrarResultados(resultado);
    }

    private static void MostrarResultados(ResultadoSimulacion resultado)
    {
        Console.WriteLine("=================================================================");
        Console.WriteLine("           CENTRO DE ENTRENAMIENTO SLUGGERS - SIMULACIÓN 1       ");
        Console.WriteLine("=================================================================");
        Console.WriteLine($"Semilla utilizada      : {resultado.SemillaUtilizada}");
        Console.WriteLine($"Duración programada    : {resultado.DuracionProgramadaMinutos:F2} min");
        Console.WriteLine($"Duración real (cierre) : {resultado.DuracionRealMinutos:F2} min");
        Console.WriteLine("-----------------------------------------------------------------");
        Console.WriteLine($"Clientes que llegaron  : {resultado.TotalLlegadas}");
        Console.WriteLine($"Clientes atendidos     : {resultado.TotalAtendidos}");
        Console.WriteLine($"Clientes perdidos      : {resultado.TotalPerdidos}");
        Console.WriteLine($"Porcentaje deserción   : {resultado.PorcentajeDesercion:F2} %");
        Console.WriteLine("-----------------------------------------------------------------");
        Console.WriteLine("Indicadores por jaula:");
        Console.WriteLine("Jaula | Velocidad | Atendidos | Espera prom. (min) | Utilización (%)");
        Console.WriteLine("------+-----------+-----------+--------------------+----------------");

        foreach (var jaula in resultado.ResultadosPorJaula)
        {
            Console.WriteLine(
                $"  {jaula.NumeroJaula,-3} | {jaula.VelocidadMph,5} mph | {jaula.ClientesAtendidos,9} | {jaula.TiempoPromedioEsperaMinutos,18:F2} | {jaula.PorcentajeUtilizacion,14:F2}");
        }

        Console.WriteLine("=================================================================");
    }
}

