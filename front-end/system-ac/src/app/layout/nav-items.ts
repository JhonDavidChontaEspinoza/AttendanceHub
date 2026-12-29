export type NavAction = 'nuevo' | 'editar' | 'eliminar';

export interface NavItem {
  label: string;
  route?: string;
  icon?: string;
  actions?: NavAction[];
  children?: NavItem[];
}

export interface NavConfig {
  items: NavItem[];
}

export function findNavActions(items: NavItem[], route: string): NavAction[] {
  for (const item of items) {
    if (item.route === route) {
      return item.actions ?? [];
    }
    const found = item.children ? findNavActions(item.children, route) : [];
    if (found.length) {
      return found;
    }
  }
  return [];
}
