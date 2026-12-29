export interface UnidadMedida {
  id: number;
  codigoSunat: string;
  codigoComercial: string;
  nombre: string;
  activo?: boolean;
}

export interface SaveUnidadMedidaPayload {
  codigoSunat: string;
  codigoComercial: string;
  nombre: string;
}
