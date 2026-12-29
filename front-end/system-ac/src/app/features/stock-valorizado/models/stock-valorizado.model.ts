export interface StockValorizadoItem {
  productoId: number;
  codigo: string;
  descripcion: string;
  udm: string;
  stockFisico: number;
  costoUnitario: number;
  totalCostoValorizado: number;
  almacenId?: number;
  almacenNombre?: string;
}

export interface StockValorizadoResponse {
  totalValorizadoGlobal: number;
  totalStockGlobal: number;
  totalProductos: number;
  items: StockValorizadoItem[];
}

export interface StockValorizadoFilter {
  almacenId?: number | null;
  search?: string;
}
