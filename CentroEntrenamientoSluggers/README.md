# CentroEntrenamientoSluggers

Proyecto en C# (.NET 8) que implementa la **Simulación 1** de eventos discretos para el centro de bateo automatizado **Sluggers Training Center**.

## Objetivo

Simular durante 360 minutos (6 horas) la llegada y atención de jugadores en tres jaulas de bateo automatizadas (70 mph, 85 mph y 95 mph) con tiempos entre arribos exponenciales (media de 6 minutos), tiempos de servicio triangulares (12, 15 y 20 minutos) y regla de abandono cuando la fila alcanza 5 o más jugadores esperando.

El sistema ejecuta 50 réplicas independientes (configurable, mínimo 50) con intervalos de confianza del 95 % para comparar lado a lado:

- **Modelo Base:** tres colas independientes con velocidades fijas.
- **Escenario A (Flexibilidad de Maquinaria):** la Jaula 3 puede reconfigurarse para atender jugadores redirigidos desde las Jaulas 1 o 2 cuando sus filas están llenas.

## Estructura por capas (Arquitectura Limpia)

```text
CentroEntrenamientoSluggers/
├── CentroEntrenamientoSluggers.sln
├── Dominio/
│   └── CentroEntrenamientoSluggers.Dominio/          # Entidades, modelos y enumeraciones
├── Aplicacion/
│   └── CentroEntrenamientoSluggers.Aplicacion/       # Motor de simulación, servicios estadísticos e interfaces
├── Infraestructura/
│   └── CentroEntrenamientoSluggers.Infraestructura/  # Generadores de variables aleatorias
├── Presentacion/
│   └── Consola/
│       └── CentroEntrenamientoSluggers.Consola/      # Interfaz de consola y punto de entrada
└── Pruebas/
    └── CentroEntrenamientoSluggers.Pruebas/          # Proyecto de pruebas automatizadas (xUnit)
```

## Cómo compilar

Desde la carpeta raíz de la solución (`CentroEntrenamientoSluggers/`):

```bash
dotnet build
```

## Cómo ejecutar

Desde la carpeta raíz de la solución (`CentroEntrenamientoSluggers/`):

```bash
dotnet run --project Presentacion/Consola/CentroEntrenamientoSluggers.Consola
```

Opcionalmente, se pueden pasar como argumentos la cantidad de réplicas (mínimo 50) y una semilla inicial manual:

```bash
dotnet run --project Presentacion/Consola/CentroEntrenamientoSluggers.Consola -- 50 12345
```

