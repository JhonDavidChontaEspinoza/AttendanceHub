export interface Rol {
  id: string;
  keyName: string;
  name: string;
}

export interface CreateRolPayload {
  keyName: string;
  translations: Record<string, string>;
}

export interface UpdateRolPayload {
  newKeyName: string;
  translations: Record<string, string>;
}

export interface SaveRolFormValue {
  keyName: string;
  esName: string;
  enName: string;
}
