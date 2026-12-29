export type TipoDocumentoIdentidad = 1 | 2 | 3;

export const TIPO_DOCUMENTO_LABELS: Record<TipoDocumentoIdentidad, string> = {
  1: 'DNI',
  2: 'Carnet de Extranjería',
  3: 'Otro',
};

export interface Empleado {
  id: number;
  tipoDocumento: TipoDocumentoIdentidad;
  numeroDocumento: string;
  codigoRfid?: string | null;
  nombres: string;
  apellidos: string;
  nombreCompleto: string;
  cargo?: string | null;
  operacionId?: number | null;
  operacionNombre?: string | null;
  activo: boolean;
}

export interface SaveEmpleadoPayload {
  tipoDocumento: TipoDocumentoIdentidad;
  numeroDocumento: string;
  codigoRfid?: string | null;
  nombres: string;
  apellidos: string;
  cargo?: string | null;
  operacionId?: number | null;
}
