export interface Operacion {
  id: number;
  codigo: string;
  nombre: string;
  activo?: boolean;
}

export interface SaveOperacionPayload {
  codigo: string;
  nombre: string;
}
