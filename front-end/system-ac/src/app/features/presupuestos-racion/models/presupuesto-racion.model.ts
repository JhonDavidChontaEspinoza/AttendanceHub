export interface PresupuestoRacion {
  id: number;
  operacionId: number;
  operacion?: string;
  tipoComidaId: number;
  tipoComida?: string;
  monto: number;
  vigenteDesde: string;
  vigenteHasta: string | null;
}

export interface SavePresupuestoRacionPayload {
  operacionId: number;
  tipoComidaId: number;
  monto: number;
  vigenteDesde: string;
  vigenteHasta: string | null;
}

export interface OperacionCatalogItem {
  id: number;
  codigo: string;
  nombre: string;
  activo?: boolean;
}

export interface TipoComidaCatalogItem {
  id: number;
  codigo: string;
  nombre: string;
}
