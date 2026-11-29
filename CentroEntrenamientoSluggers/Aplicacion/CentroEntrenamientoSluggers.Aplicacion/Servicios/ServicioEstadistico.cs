using CentroEntrenamientoSluggers.Aplicacion.Interfaces;
using CentroEntrenamientoSluggers.Dominio.Modelos;

namespace CentroEntrenamientoSluggers.Aplicacion.Servicios;

/// <summary>
/// Calcula promedio, desviación estándar, error estándar e intervalo de confianza al 95% usando t de Student.
/// </summary>
public sealed class ServicioEstadistico : IServicioEstadistico
{
    // Cuantil normal estándar bilateral para 95% de confianza (alpha/2 = 0.025).
    private const double ValorCriticoNormal95 = 1.959963984540054;

    public EstadisticaIndicador CalcularEstadistica(string nombreIndicador, string unidad, IReadOnlyList<double> valores)
    {
        ArgumentNullException.ThrowIfNull(valores);

        if (valores.Count < 2)
        {
            throw new ArgumentException("Se requieren al menos dos valores para calcular el intervalo de confianza.", nameof(valores));
        }

        int n = valores.Count;
        double promedio = valores.Average();
        double sumaCuadrados = valores.Sum(v => Math.Pow(v - promedio, 2));
        double desviacionEstandar = Math.Sqrt(sumaCuadrados / (n - 1));
        double errorEstandar = desviacionEstandar / Math.Sqrt(n);
        double valorCriticoT = ObtenerValorCriticoT95(n - 1);
        double margenError = valorCriticoT * errorEstandar;

        return new EstadisticaIndicador
        {
            NombreIndicador = nombreIndicador,
            Unidad = unidad,
            Promedio = promedio,
            DesviacionEstandar = desviacionEstandar,
            ErrorEstandar = errorEstandar,
            LimiteInferior = promedio - margenError,
            LimiteSuperior = promedio + margenError
        };
    }

    private static double ObtenerValorCriticoT95(int gradosLibertad)
    {
        // Expansión de Cornish-Fisher para aproximar t_{0.025, v} con alta precisión para v >= 30.
        double z = ValorCriticoNormal95;
        double z2 = z * z;
        double z3 = z2 * z;
        double z5 = z3 * z2;
        double z7 = z5 * z2;
        double z9 = z7 * z2;

        double v = gradosLibertad;
        double v2 = v * v;
        double v3 = v2 * v;
        double v4 = v3 * v;

        return z
            + (z3 + z) / (4.0 * v)
            + (5.0 * z5 + 16.0 * z3 + 3.0 * z) / (96.0 * v2)
            + (3.0 * z7 + 19.0 * z5 + 17.0 * z3 - 15.0 * z) / (384.0 * v3)
            + (79.0 * z9 + 776.0 * z7 + 1482.0 * z5 - 1920.0 * z3 - 945.0 * z) / (92160.0 * v4);
    }
}

