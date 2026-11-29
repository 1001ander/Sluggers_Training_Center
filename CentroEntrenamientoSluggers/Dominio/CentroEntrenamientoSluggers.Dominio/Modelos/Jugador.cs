using CentroEntrenamientoSluggers.Dominio.Enumeraciones;

namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Representa a un jugador que llega al centro de bateo.
/// </summary>
public sealed class Jugador
{
    public int Id { get; }
    public double TiempoLlegada { get; }
    public int JaulaPreferida { get; }
    public int JaulaAsignada { get; set; }
    public double TiempoServicio { get; set; }
    public double TiempoInicioServicio { get; set; }
    public double TiempoFinServicio { get; set; }
    public double TiempoEspera { get; set; }
    public EstadoJugador Estado { get; set; }

    public Jugador(int id, double tiempoLlegada, int jaulaPreferida)
    {
        Id = id;
        TiempoLlegada = tiempoLlegada;
        JaulaPreferida = jaulaPreferida;
        JaulaAsignada = jaulaPreferida;
        Estado = EstadoJugador.EnEspera;
    }
}

