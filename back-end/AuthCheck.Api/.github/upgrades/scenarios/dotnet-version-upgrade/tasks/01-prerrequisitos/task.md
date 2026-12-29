# 01-prerrequisitos: Verificar prerrequisitos

Confirmar que el entorno está listo para el salto a .NET 10 antes de tocar la solución. Esto incluye verificar la disponibilidad del SDK objetivo y revisar si existe cualquier restricción de configuración que pueda bloquear el upgrade. La salida de esta tarea debe dejar claro que el resto del plan puede ejecutarse sin sorpresas de toolchain.

## Scope Inventory
- **Proyecto afectado**: la solución completa AuthCheck.sln, porque esta tarea solo valida el entorno previo al upgrade.
- **Concerns**: disponibilidad del SDK de destino y posibles restricciones de configuración global.
- **Change signals**: no se esperan cambios de código en esta tarea; solo validación de prerequisites.

## Findings
- El SDK compatible con .NET 10 está instalado correctamente en el entorno.
- No se encontró ningún `global.json` en la raíz del repositorio, así que no hay una versión de SDK anclada que bloquee el upgrade.
- La solución ya está en .NET moderno (net9.0), por lo que no hay una migración estructural previa que resolver en esta fase.

**Done when**: El SDK de .NET 10 está validado y no hay bloqueos de entorno o configuración que impidan continuar con la actualización.
