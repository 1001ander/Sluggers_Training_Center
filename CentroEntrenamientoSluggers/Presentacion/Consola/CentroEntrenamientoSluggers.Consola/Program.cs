using CentroEntrenamientoSluggers.Aplicacion.Servicios;
using CentroEntrenamientoSluggers.Consola;
using CentroEntrenamientoSluggers.Dominio.Modelos;
using CentroEntrenamientoSluggers.Infraestructura.Generadores;

int semilla = args.Length > 0 && int.TryParse(args[0], out int semillaArgumento)
    ? semillaArgumento
    : 12345;

var configuracion = new ConfiguracionSimulacion { Semilla = semilla };
var generador = new GeneradorAleatorio(configuracion.Semilla);
var motor = new MotorSimulacion(generador);
var aplicacion = new AplicacionConsola(motor);

aplicacion.Ejecutar(configuracion);
