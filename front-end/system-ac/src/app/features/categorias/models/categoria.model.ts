export interface Categoria {
  id: number;
  nombre: string;
  descripcion: string | null;
  activo?: boolean;
}

export interface SaveCategoriaPayload {
  nombre: string;
  descripcion: string | null;
}
