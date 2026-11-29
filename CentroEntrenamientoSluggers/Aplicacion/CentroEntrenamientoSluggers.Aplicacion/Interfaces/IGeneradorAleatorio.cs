namespace CentroEntrenamientoSluggers.Aplicacion.Interfaces;

/// <summary>
/// Define las operaciones para generar variables aleatorias con distintas distribuciones.
/// </summary>
public interface IGeneradorAleatorio
{
    double GenerarUniforme();
    double GenerarExponencial(double media);
    double GenerarTriangular(double minimo, double moda, double maximo);
}

