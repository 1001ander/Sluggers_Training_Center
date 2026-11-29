using CentroEntrenamientoSluggers.Aplicacion.Interfaces;
using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Aplicacion.Servicios;

/// <summary>
/// Ejecuta múltiples réplicas independientes de la simulación y resume los indicadores estadísticos.
/// </summary>
public sealed class ServicioExperimentoSimulacion : IServicioExperimentoSimulacion
{
    private const int MinimoReplicasPermitido = 50;

    private readonly Func<int, IGeneradorAleatorio> _crearGenerador;
    private readonly IServicioEstadistico _servicioEstadistico;

    public ServicioExperimentoSimulacion(
        Func<int, IGeneradorAleatorio> crearGenerador,
        IServicioEstadistico servicioEstadistico)
    {
        _crearGenerador = crearGenerador ?? throw new ArgumentNullException(nameof(crearGenerador));
        _servicioEstadistico = servicioEstadistico ?? throw new ArgumentNullException(nameof(servicioEstadistico));
    }

    public ResultadoMultiplesReplicas EjecutarReplicas(ConfiguracionSimulacion configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        if (configuracion.CantidadReplicas < MinimoReplicasPermitido)
        {
            throw new ArgumentOutOfRangeException(
                nameof(configuracion),
                $"La cantidad mínima de réplicas independientes es {MinimoReplicasPermitido}.");
        }

        var resultadosIndividuales = new List<ResultadoSimulacion>(configuracion.CantidadReplicas);

        for (int i = 0; i < configuracion.CantidadReplicas; i++)
        {
            int semillaReplica = configuracion.Semilla + i;
            var configuracionReplica = new ConfiguracionSimulacion
            {
                DuracionMinutos = configuracion.DuracionMinutos,
                TiempoMedioEntreLlegadasMinutos = configuracion.TiempoMedioEntreLlegadasMinutos,
                TiempoServicioMinimoMinutos = configuracion.TiempoServicioMinimoMinutos,
                TiempoServicioModaMinutos = configuracion.TiempoServicioModaMinutos,
                TiempoServicioMaximoMinutos = configuracion.TiempoServicioMaximoMinutos,
                UmbralAbandonoFila = configuracion.UmbralAbandonoFila,
                Semilla = semillaReplica,
                CantidadReplicas = 1,
                HabilitarFlexibilidadJaula3 = configuracion.HabilitarFlexibilidadJaula3
            };

            var generador = _crearGenerador(semillaReplica);
            var motor = new MotorSimulacion(generador);
            var resultadoReplica = motor.Ejecutar(configuracionReplica);

            if (resultadoReplica.TotalLlegadas != resultadoReplica.TotalAtendidos + resultadoReplica.TotalPerdidos)
            {
                throw new InvalidOperationException(
                    $"Inconsistencia en la réplica {i + 1}: llegados ({resultadoReplica.TotalLlegadas}) != atendidos ({resultadoReplica.TotalAtendidos}) + perdidos ({resultadoReplica.TotalPerdidos}).");
            }

            resultadosIndividuales.Add(resultadoReplica);
        }

        var indicadores = new List<EstadisticaIndicador>
        {
            _servicioEstadistico.CalcularEstadistica(
                "Tiempo de espera Jaula 1",
                "min",
                resultadosIndividuales.Select(r => r.ResultadosPorJaula[0].TiempoPromedioEsperaMinutos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Tiempo de espera Jaula 2",
                "min",
                resultadosIndividuales.Select(r => r.ResultadosPorJaula[1].TiempoPromedioEsperaMinutos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Tiempo de espera Jaula 3",
                "min",
                resultadosIndividuales.Select(r => r.ResultadosPorJaula[2].TiempoPromedioEsperaMinutos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Utilización Jaula 1",
                "%",
                resultadosIndividuales.Select(r => r.ResultadosPorJaula[0].PorcentajeUtilizacion).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Utilización Jaula 2",
                "%",
                resultadosIndividuales.Select(r => r.ResultadosPorJaula[1].PorcentajeUtilizacion).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Utilización Jaula 3",
                "%",
                resultadosIndividuales.Select(r => r.ResultadosPorJaula[2].PorcentajeUtilizacion).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Tasa de deserción",
                "%",
                resultadosIndividuales.Select(r => r.PorcentajeDesercion).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Clientes que llegaron",
                "cant.",
                resultadosIndividuales.Select(r => (double)r.TotalLlegadas).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Clientes atendidos (total)",
                "cant.",
                resultadosIndividuales.Select(r => (double)r.TotalAtendidos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Clientes atendidos Jaula 1",
                "cant.",
                resultadosIndividuales.Select(r => (double)r.ResultadosPorJaula[0].ClientesAtendidos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Clientes atendidos Jaula 2",
                "cant.",
                resultadosIndividuales.Select(r => (double)r.ResultadosPorJaula[1].ClientesAtendidos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Clientes atendidos Jaula 3",
                "cant.",
                resultadosIndividuales.Select(r => (double)r.ResultadosPorJaula[2].ClientesAtendidos).ToList()),
            _servicioEstadistico.CalcularEstadistica(
                "Clientes perdidos",
                "cant.",
                resultadosIndividuales.Select(r => (double)r.TotalPerdidos).ToList())
        };

        return new ResultadoMultiplesReplicas
        {
            CantidadReplicas = configuracion.CantidadReplicas,
            SemillaInicial = configuracion.Semilla,
            Indicadores = indicadores,
            ResultadosIndividuales = resultadosIndividuales
        };
    }

    public ResultadoComparacionEscenarios CompararEscenarios(ConfiguracionSimulacion configuracionBase)
    {
        ArgumentNullException.ThrowIfNull(configuracionBase);

        var configBase = new ConfiguracionSimulacion
        {
            DuracionMinutos = configuracionBase.DuracionMinutos,
            TiempoMedioEntreLlegadasMinutos = configuracionBase.TiempoMedioEntreLlegadasMinutos,
            TiempoServicioMinimoMinutos = configuracionBase.TiempoServicioMinimoMinutos,
            TiempoServicioModaMinutos = configuracionBase.TiempoServicioModaMinutos,
            TiempoServicioMaximoMinutos = configuracionBase.TiempoServicioMaximoMinutos,
            UmbralAbandonoFila = configuracionBase.UmbralAbandonoFila,
            Semilla = configuracionBase.Semilla,
            CantidadReplicas = configuracionBase.CantidadReplicas,
            HabilitarFlexibilidadJaula3 = false
        };

        var configEscenarioA = new ConfiguracionSimulacion
        {
            DuracionMinutos = configuracionBase.DuracionMinutos,
            TiempoMedioEntreLlegadasMinutos = configuracionBase.TiempoMedioEntreLlegadasMinutos,
            TiempoServicioMinimoMinutos = configuracionBase.TiempoServicioMinimoMinutos,
            TiempoServicioModaMinutos = configuracionBase.TiempoServicioModaMinutos,
            TiempoServicioMaximoMinutos = configuracionBase.TiempoServicioMaximoMinutos,
            UmbralAbandonoFila = configuracionBase.UmbralAbandonoFila,
            Semilla = configuracionBase.Semilla,
            CantidadReplicas = configuracionBase.CantidadReplicas,
            HabilitarFlexibilidadJaula3 = true
        };

        return new ResultadoComparacionEscenarios
        {
            ModeloBase = EjecutarReplicas(configBase),
            EscenarioA = EjecutarReplicas(configEscenarioA)
        };
    }
}

