using CentroEntrenamientoSluggers.Aplicacion.Interfaces;

namespace CentroEntrenamientoSluggers.Infraestructura.Generadores;

/// <summary>
/// Implementa la generación de números aleatorios con distribuciones uniforme, exponencial y triangular.
/// </summary>
public sealed class GeneradorAleatorio : IGeneradorAleatorio
{
    private readonly Random _aleatorio;

    public GeneradorAleatorio(int semilla)
    {
        _aleatorio = new Random(semilla);
    }

    public double GenerarUniforme()
    {
        // Evita el valor exacto 0.0 para proteger el cálculo del logaritmo natural.
        return 1.0 - _aleatorio.NextDouble();
    }

    public double GenerarExponencial(double media)
    {
        if (media <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(media), "La media debe ser mayor que cero.");
        }

        double u = GenerarUniforme();
        return -media * Math.Log(u);
    }

    public double GenerarTriangular(double minimo, double moda, double maximo)
    {
        if (minimo > moda || moda > maximo || minimo >= maximo)
        {
            throw new ArgumentException("Los parámetros de la distribución triangular deben cumplir: mínimo <= moda <= máximo y mínimo < máximo.");
        }

        double u = GenerarUniforme();
        double puntoCorte = (moda - minimo) / (maximo - minimo);

        if (u < puntoCorte)
        {
            return minimo + Math.Sqrt(u * (maximo - minimo) * (moda - minimo));
        }

        return maximo - Math.Sqrt((1.0 - u) * (maximo - minimo) * (maximo - moda));
    }
}

