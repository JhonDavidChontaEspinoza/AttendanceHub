export interface Almacen {
  id: number;
  nombre: string;
  codigoSunat: string;
  activo?: boolean;
}

export interface SaveAlmacenPayload {
  nombre: string;
  codigoSunat: string;
}
