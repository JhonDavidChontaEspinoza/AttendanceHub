# System AC

Aplicación web para gestionar el abastecimiento de insumos de comedor en campamentos mineros: requisiciones de insumos con presupuesto por ración (desayuno, almuerzo y cena) y Kardex de almacén valorizado. Este repositorio es el **frontend**; consume la API `SystemAcApi`.

Más detalle del dominio en [docs/01-overview.md](docs/01-overview.md).

## Tecnologías
- Angular 22 (componentes standalone y signals)
- TypeScript 6
- Tailwind CSS 4
- TanStack Table (`@tanstack/angular-table`) y Angular CDK (diálogos)
- jsPDF y jspdf-autotable (reportes PDF)
- Vitest (pruebas unitarias)
- Docker y Nginx (despliegue)

## Requisitos previos
- Node.js 24 o superior (la imagen Docker usa 24) y npm 11
- Backend `SystemAcApi` en ejecución (.NET 10 y PostgreSQL)
- Acceso al servicio de autenticación externo configurado en `src/environments/environments.ts`

## Instalación
```bash
npm install
```

## Configuración
Las URLs de los servicios están en `src/environments/environments.ts`:

| Variable | Uso |
|---|---|
| `systemApiBaseUrl` | API de System AC (por defecto `http://localhost:5186/api/v1`) |
| `apiBaseUrl` | Servicio de autenticación |
| `tenantId` | Identificador del tenant |

## Puesta en marcha
```bash
npm start          # servidor de desarrollo en http://localhost:4200
npm test           # pruebas unitarias
npm run build      # compilación de producción en dist/system-ac
```

Con Docker:
```bash
docker build -t system-ac-front .
docker run -p 8080:80 system-ac-front
```
