using CentroEntrenamientoSluggers.Aplicacion.Interfaces;
using CentroEntrenamientoSluggers.Dominio.Enumeraciones;
using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Aplicacion.Servicios;

/// <summary>
/// Motor de simulación de eventos discretos para el centro de bateo Sluggers Training Center.
/// </summary>
public sealed class MotorSimulacion : IMotorSimulacion
{
    private readonly IGeneradorAleatorio _generador;

    public MotorSimulacion(IGeneradorAleatorio generador)
    {
        _generador = generador ?? throw new ArgumentNullException(nameof(generador));
    }

    public ResultadoSimulacion Ejecutar(ConfiguracionSimulacion configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        var jaulas = CrearJaulas();
        var colaEventos = new PriorityQueue<Evento, double>();

        double reloj = 0.0;
        int contadorJugadores = 0;
        int totalLlegadas = 0;
        int totalAtendidos = 0;
        int totalPerdidos = 0;

        ProgramarSiguienteLlegada(reloj, configuracion, colaEventos);

        while (colaEventos.Count > 0)
        {
            var eventoActual = colaEventos.Dequeue();
            reloj = eventoActual.Tiempo;

            if (eventoActual.Tipo == TipoEvento.LlegadaJugador)
            {
                totalLlegadas++;
                contadorJugadores++;

                ProgramarSiguienteLlegada(reloj, configuracion, colaEventos);

                int numeroJaula = SeleccionarJaulaPreferida(jaulas);
                var jugador = new Jugador(contadorJugadores, reloj, numeroJaula);
                var jaula = jaulas[numeroJaula - 1];

                ProcesarLlegada(reloj, jugador, jaula, configuracion, colaEventos, ref totalPerdidos);
            }
            else if (eventoActual.Tipo == TipoEvento.FinServicio && eventoActual.NumeroJaula.HasValue)
            {
                var jaula = jaulas[eventoActual.NumeroJaula.Value - 1];
                ProcesarFinalizacionServicio(reloj, jaula, configuracion, colaEventos, ref totalAtendidos);
            }
        }

        double duracionReal = Math.Max(configuracion.DuracionMinutos, reloj);
        return ConstruirResultado(configuracion, duracionReal, totalLlegadas, totalAtendidos, totalPerdidos, jaulas);
    }

    private static List<Jaula> CrearJaulas() =>
    [
        new Jaula(1, 70, 0.40),
        new Jaula(2, 85, 0.45),
        new Jaula(3, 95, 0.15)
    ];

    private void ProgramarSiguienteLlegada(
        double relojActual,
        ConfiguracionSimulacion configuracion,
        PriorityQueue<Evento, double> colaEventos)
    {
        double tiempoEntreLlegadas = _generador.GenerarExponencial(configuracion.TiempoMedioEntreLlegadasMinutos);
        double tiempoLlegada = relojActual + tiempoEntreLlegadas;

        if (tiempoLlegada <= configuracion.DuracionMinutos)
        {
            colaEventos.Enqueue(new Evento(tiempoLlegada, TipoEvento.LlegadaJugador), tiempoLlegada);
        }
    }

    private int SeleccionarJaulaPreferida(IReadOnlyList<Jaula> jaulas)
    {
        double u = _generador.GenerarUniforme();
        double acumulado = 0.0;

        foreach (var jaula in jaulas)
        {
            acumulado += jaula.ProbabilidadEleccion;
            if (u < acumulado)
            {
                return jaula.Numero;
            }
        }

        return jaulas[^1].Numero;
    }

    private void ProcesarLlegada(
        double relojActual,
        Jugador jugador,
        Jaula jaula,
        ConfiguracionSimulacion configuracion,
        PriorityQueue<Evento, double> colaEventos,
        ref int totalPerdidos)
    {
        if (!jaula.EstaOcupada)
        {
            IniciarServicio(relojActual, jugador, jaula, configuracion, colaEventos);
            return;
        }

        if (jaula.FilaEspera.Count >= configuracion.UmbralAbandonoFila)
        {
            jugador.Estado = EstadoJugador.Abandono;
            totalPerdidos++;
            return;
        }

        jugador.Estado = EstadoJugador.EnEspera;
        jaula.FilaEspera.Enqueue(jugador);
    }

    private void ProcesarFinalizacionServicio(
        double relojActual,
        Jaula jaula,
        ConfiguracionSimulacion configuracion,
        PriorityQueue<Evento, double> colaEventos,
        ref int totalAtendidos)
    {
        if (jaula.JugadorActual is not null)
        {
            var jugadorFinalizado = jaula.JugadorActual;
            jugadorFinalizado.Estado = EstadoJugador.Atendido;
            jaula.TiempoTotalOcupada += jugadorFinalizado.TiempoServicio;
            jaula.CantidadAtendidos++;
            totalAtendidos++;
            jaula.JugadorActual = null;
        }

        if (jaula.FilaEspera.Count > 0)
        {
            var siguienteJugador = jaula.FilaEspera.Dequeue();
            IniciarServicio(relojActual, siguienteJugador, jaula, configuracion, colaEventos);
        }
    }

    private void IniciarServicio(
        double relojActual,
        Jugador jugador,
        Jaula jaula,
        ConfiguracionSimulacion configuracion,
        PriorityQueue<Evento, double> colaEventos)
    {
        double tiempoServicio = _generador.GenerarTriangular(
            configuracion.TiempoServicioMinimoMinutos,
            configuracion.TiempoServicioModaMinutos,
            configuracion.TiempoServicioMaximoMinutos);

        jugador.TiempoEspera = relojActual - jugador.TiempoLlegada;
        jugador.TiempoServicio = tiempoServicio;
        jugador.TiempoInicioServicio = relojActual;
        jugador.TiempoFinServicio = relojActual + tiempoServicio;
        jugador.Estado = EstadoJugador.EnServicio;

        jaula.TiempoEsperaAcumulado += jugador.TiempoEspera;
        jaula.JugadorActual = jugador;

        colaEventos.Enqueue(new Evento(jugador.TiempoFinServicio, TipoEvento.FinServicio, jaula.Numero), jugador.TiempoFinServicio);
    }

    private static ResultadoSimulacion ConstruirResultado(
        ConfiguracionSimulacion configuracion,
        double duracionReal,
        int totalLlegadas,
        int totalAtendidos,
        int totalPerdidos,
        IReadOnlyList<Jaula> jaulas)
    {
        var resultadosPorJaula = jaulas.Select(j => new ResultadoJaula
        {
            NumeroJaula = j.Numero,
            VelocidadMph = j.VelocidadMph,
            ClientesAtendidos = j.CantidadAtendidos,
            TiempoPromedioEsperaMinutos = j.CantidadAtendidos > 0
                ? j.TiempoEsperaAcumulado / j.CantidadAtendidos
                : 0.0,
            PorcentajeUtilizacion = duracionReal > 0.0
                ? (j.TiempoTotalOcupada / duracionReal) * 100.0
                : 0.0
        }).ToList();

        double porcentajeDesercion = totalLlegadas > 0
            ? ((double)totalPerdidos / totalLlegadas) * 100.0
            : 0.0;

        return new ResultadoSimulacion
        {
            SemillaUtilizada = configuracion.Semilla,
            DuracionProgramadaMinutos = configuracion.DuracionMinutos,
            DuracionRealMinutos = duracionReal,
            TotalLlegadas = totalLlegadas,
            TotalAtendidos = totalAtendidos,
            TotalPerdidos = totalPerdidos,
            PorcentajeDesercion = porcentajeDesercion,
            ResultadosPorJaula = resultadosPorJaula
        };
    }
}

