
-- ============================================================
-- ⚠️ ADVERTENCIA: SCRIPT DESTRUCTIVO
-- ============================================================
--
-- NOMBRE: reset-system-ac.sql
--
-- PROPÓSITO:
-- Eliminar todos los registros de las tablas del esquema
-- system_ac para reiniciar los datos durante DESARROLLO / TESTING.
--
-- USO PERMITIDO:
-- EXCLUSIVAMENTE en entornos de DESARROLLO y TESTING.
--
-- RESTRICCIONES:
-- ❌ PROHIBIDO ejecutar en PRODUCCIÓN.
-- ❌ NO ejecutar bajo ninguna circunstancia en producción.
-- ❌ NO utilizar en bases de datos con información real.
--
-- EFECTOS:
-- 1. Elimina todos los registros del esquema system_ac.
-- 2. Reinicia las secuencias de identificadores.
-- 3. CASCADE puede afectar tablas relacionadas de otros esquemas.
--
-- IMPORTANTE:
-- Verificar siempre la conexión y el entorno antes de ejecutar.
-- Esta operación es destructiva y puede provocar pérdida
-- irreversible de información.
--
-- ============================================================
-- SOLO DESARROLLO / TESTING - NUNCA PRODUCCIÓN
-- ============================================================

BEGIN;

DO $$
DECLARE
    r RECORD;
BEGIN
    FOR r IN
        SELECT tablename
        FROM pg_tables
        WHERE schemaname = 'system_ac'
    LOOP
        EXECUTE format(
            'TRUNCATE TABLE %I.%I RESTART IDENTITY CASCADE',
            'system_ac',
            r.tablename
        );
    END LOOP;
END $$;

COMMIT;
