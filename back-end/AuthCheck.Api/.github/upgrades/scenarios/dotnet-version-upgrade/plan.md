# Plan de actualización a .NET 10

## Overview

**Target**: Actualizar la solución AuthCheck.Service de .NET 9 a .NET 10 LTS.
**Scope**: 5 proyectos SDK-style con dependencias modernas, una actualización atómica de toda la solución y validación final de build y pruebas.

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 5 proyectos, todos en .NET moderno, con una estructura de dependencias clara y una solución lo bastante pequeña como para validar el cambio en una sola pasada.

## Tasks

### 01-prerrequisitos: Verificar prerrequisitos

Confirmar que el entorno está listo para el salto a .NET 10 antes de tocar la solución. Esto incluye verificar la disponibilidad del SDK objetivo y revisar si existe cualquier restricción de configuración que pueda bloquear el upgrade. La salida de esta tarea debe dejar claro que el resto del plan puede ejecutarse sin sorpresas de toolchain.

**Done when**: El SDK de .NET 10 está validado y no hay bloqueos de entorno o configuración que impidan continuar con la actualización.

---

### 02-actualizacion-soluccion: Actualizar toda la solución

Elevar los cinco proyectos de la solución a net10.0 y aplicar las actualizaciones de paquetes recomendadas por el análisis. Esta tarea concentra los cambios funcionales y de compatibilidad detectados, con especial atención a AuthCheck.Infrastructure por su volumen de incidencias en APIs y dependencias de identidad/EF Core. El objetivo es dejar toda la solución alineada con .NET 10 antes de la validación final.

**Done when**: Todos los proyectos apuntan a net10.0, los paquetes necesarios están actualizados y las incidencias de compatibilidad detectadas por el análisis están corregidas o justificadas.

---

### 03-validacion-final: Validar la solución

Comprobar que el upgrade quedó estable en toda la solución. La validación debe incluir restauración de paquetes, compilación completa de la solución y ejecución de las pruebas unitarias para detectar cualquier efecto secundario del salto a .NET 10. Si aparecen errores, esta tarea debe cerrarlos hasta que la solución vuelva a quedar verde.

**Done when**: La solución restaura, compila y pasa las pruebas sin errores bloqueantes.
