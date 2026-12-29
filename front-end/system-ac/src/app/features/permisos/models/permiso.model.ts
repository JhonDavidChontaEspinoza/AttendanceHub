export interface PermissionTreeNode {
  id: number;
  title: string;
  icon: string | null;
  controlType: string;
  parentId: number | null;
  order: number;
  children: PermissionTreeNode[];
}

export interface RolOption {
  id: string;
  keyName: string;
  name: string;
}

export interface UpdateRolePermissionsPayload {
  roleId: string;
  permissionIds: number[];
}
