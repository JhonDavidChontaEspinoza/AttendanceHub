export interface Producto {
  id: number;
  codigo: string;
  nombre: string;
  precio: number;
  unidadMedidaId: number;
  unidadMedida?: string;
  categoriaId: number;
  categoria?: string;
  activo?: boolean;
}

export interface SaveProductoPayload {
  codigo: string;
  nombre: string;
  precio: number;
  unidadMedidaId: number;
  categoriaId: number;
}

export interface UnidadMedidaCatalogItem {
  id: number;
  codigoSunat: string;
  codigoComercial: string;
  nombre: string;
  activo?: boolean;
}

export interface CategoriaCatalogItem {
  id: number;
  nombre: string;
  descripcion?: string | null;
  activo?: boolean;
}

export interface KardexImportRow {
  codigo: string;
  descripcion: string;
  udm: string;
  stock: number;
  costoTotal: number;
}

export interface KardexImportParsedResult {
  items: KardexImportRow[];
  totalProductos: number;
  totalConStock: number;
  totalSinStock: number;
  totalValorizado: number;
  fechaDetectada?: string;
}

export interface KardexImportDisponibilidad {
  puedeImportar: boolean;
  totalProductos: number;
  totalMovimientos: number;
  motivo?: string;
}

export interface ImportInitialKardexPayload {
  fecha: string;
  documento?: string;
  items: KardexImportRow[];
}

export interface ImportInitialKardexResponse {
  totalProductos: number;
  totalUnidadesMedidaCreadas: number;
  totalLineasKardex: number;
  totalValorizado: number;
  movimientoId: number | null;
  mensaje: string;
}
