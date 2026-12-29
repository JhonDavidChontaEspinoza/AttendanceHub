export type TipoMarcacion = 1 | 2 | 3 | 4 | 5;

export const TIPO_MARCACION = {
  ENTRADA: 1 as TipoMarcacion,
  SALIDA_ALMUERZO: 2 as TipoMarcacion,
  VOLVER_ALMUERZO: 3 as TipoMarcacion,
  SALIDA: 4 as TipoMarcacion,
  EMERGENCIA: 5 as TipoMarcacion,
} as const;

export type MetodoIdentificacion = 1 | 2 | 3;

export const METODO_IDENTIFICACION = {
  RFID: 1 as MetodoIdentificacion,
  DOCUMENTO: 2 as MetodoIdentificacion,
  MANUAL: 3 as MetodoIdentificacion,
} as const;

export interface MarcacionReciente {
  id: number;
  empleadoId: number;
  numeroDocumento: string;
  nombreCompleto: string;
  cargo?: string | null;
  tipoMarcacion: TipoMarcacion;
  metodoIdentificacion: MetodoIdentificacion;
  fechaHoraUtc: string;
  fechaJornada: string;
  notas?: string | null;
  esAlerta: boolean;
}

export interface EstadoTerminal {
  terminalId: number | null;
  codigo: string;
  nombre: string;
  ubicacion: string;
  servidorUtc: string;
  enLinea: boolean;
}

export interface RegistrarMarcacionPayload {
  codigo: string;
  tipoMarcacion: TipoMarcacion;
  metodoIdentificacion?: MetodoIdentificacion | null;
  notas?: string | null;
  terminalId?: number | null;
}
