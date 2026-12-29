export interface Usuario {
  id: string;
  userName: string;
  email: string;
  roles: string[];
}

export interface RoleCatalogItem {
  id: string;
  keyName: string;
  name: string;
}

export interface CreateUsuarioPayload {
  userName: string;
  email: string;
  password: string;
  roles: string[];
}

export interface UpdateUsuarioPayload {
  userName: string;
  email: string;
  password?: string | null;
  roles: string[];
}

export interface SaveUsuarioFormValue {
  userName: string;
  email: string;
  password: string;
  roles: string[];
}
