import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { UsuarioHttpRepository } from './usuario-http.repository';
import { UsuarioFacade } from './usuario.facade';

describe('UsuarioFacade', () => {
  const repoMock = {
    getAll: vi.fn(),
    getById: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    delete: vi.fn(),
    getRolesByTenant: vi.fn(),
  };

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        UsuarioFacade,
        { provide: UsuarioHttpRepository, useValue: repoMock },
      ],
    });
  });

  it('loads users and tenant roles on init', () => {
    const users = [{ id: 'u1', userName: 'pgonzales', email: 'p@x.com', roles: ['Employee'] }];
    const roles = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
    repoMock.getAll.mockReturnValue(of(users));
    repoMock.getRolesByTenant.mockReturnValue(of(roles));

    const facade = TestBed.inject(UsuarioFacade);
    facade.loadInitialData();

    expect(facade.usuarios()).toEqual(users);
    expect(facade.roles()).toEqual(roles);
    expect(facade.loading()).toBe(false);
  });

  it('creates a new user and reloads list', () => {
    const created = { id: 'u2', userName: 'mrojas', email: 'm@x.com', roles: ['Employee'] };
    repoMock.create.mockReturnValue(of(created));
    repoMock.getAll.mockReturnValue(of([created]));
    const onSuccess = vi.fn();

    const facade = TestBed.inject(UsuarioFacade);
    facade.save(
      { userName: 'mrojas', email: 'm@x.com', password: 'Password123!', roles: ['Employee'] },
      null,
      onSuccess
    );

    expect(repoMock.create).toHaveBeenCalledWith({
      userName: 'mrojas',
      email: 'm@x.com',
      password: 'Password123!',
      roles: ['Employee'],
    });
    expect(onSuccess).toHaveBeenCalled();
    expect(facade.usuarios()).toEqual([created]);
  });

  it('sets formError when saving fails', () => {
    repoMock.update.mockReturnValue(throwError(() => new Error('Error de servidor')));
    const facade = TestBed.inject(UsuarioFacade);

    facade.save(
      { userName: 'mrojas', email: 'm@x.com', password: '', roles: [] },
      'u2',
      vi.fn()
    );

    expect(facade.formError()).toBe('Error de servidor');
  });
});
