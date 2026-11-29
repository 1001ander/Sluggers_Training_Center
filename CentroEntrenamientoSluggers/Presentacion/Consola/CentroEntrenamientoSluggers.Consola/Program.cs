using CentroEntrenamientoSluggers.Aplicacion.Servicios;
using CentroEntrenamientoSluggers.Consola;
using CentroEntrenamientoSluggers.Dominio.Modelos;
using CentroEntrenamientoSluggers.Infraestructura.Generadores;

int cantidadReplicas = args.Length > 0 && int.TryParse(args[0], out int replicasArgumento)
    ? replicasArgumento
    : 50;

int semilla = args.Length > 1 && int.TryParse(args[1], out int semillaArgumento)
    ? semillaArgumento
    : 12345;

var configuracion = new ConfiguracionSimulacion
{
    CantidadReplicas = cantidadReplicas,
    Semilla = semilla
};

var servicioEstadistico = new ServicioEstadistico();
var servicioExperimento = new ServicioExperimentoSimulacion(
    semillaReplica => new GeneradorAleatorio(semillaReplica),
    servicioEstadistico);
var aplicacion = new AplicacionConsola(servicioExperimento);

aplicacion.Ejecutar(configuracion);
