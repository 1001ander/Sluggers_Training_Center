namespace CentroEntrenamientoSluggers.Dominio.Modelos;

/// <summary>
/// Representa una jaula de bateo automatizada con su fila independiente.
/// </summary>
public sealed class Jaula
{
    public int Numero { get; }
    public int VelocidadMph { get; }
    public double ProbabilidadEleccion { get; }
    public Jugador? JugadorActual { get; set; }
    public Queue<Jugador> FilaEspera { get; } = new();
    public double TiempoTotalOcupada { get; set; }
    public double TiempoEsperaAcumulado { get; set; }
    public int CantidadAtendidos { get; set; }

    public bool EstaOcupada => JugadorActual is not null;

    public Jaula(int numero, int velocidadMph, double probabilidadEleccion)
    {
        Numero = numero;
        VelocidadMph = velocidadMph;
        ProbabilidadEleccion = probabilidadEleccion;
    }
}

