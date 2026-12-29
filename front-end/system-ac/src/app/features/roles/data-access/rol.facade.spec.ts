import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { RolHttpRepository } from './rol-http.repository';
import { RolFacade } from './rol.facade';

describe('RolFacade', () => {
  const repoMock = {
    getAllByTenant: vi.fn(),
    getById: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    delete: vi.fn(),
  };

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        RolFacade,
        { provide: RolHttpRepository, useValue: repoMock },
      ],
    });
  });

  it('loads tenant roles on init', () => {
    const roles = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
    repoMock.getAllByTenant.mockReturnValue(of(roles));

    const facade = TestBed.inject(RolFacade);
    facade.loadAll();

    expect(facade.roles()).toEqual(roles);
    expect(facade.loading()).toBe(false);
  });

  it('creates a new role and reloads list', () => {
    const created = { id: 'r2', keyName: 'Supervisor', name: 'Supervisor' };
    repoMock.create.mockReturnValue(of(created));
    repoMock.getAllByTenant.mockReturnValue(of([created]));
    const onSuccess = vi.fn();

    const facade = TestBed.inject(RolFacade);
    facade.save({ keyName: 'Supervisor', esName: 'Supervisor', enName: '' }, null, onSuccess);

    expect(repoMock.create).toHaveBeenCalledWith({
      keyName: 'Supervisor',
      translations: { es: 'Supervisor' },
    });
    expect(onSuccess).toHaveBeenCalled();
    expect(facade.roles()).toEqual([created]);
  });

  it('updates a role sending newKeyName', () => {
    repoMock.update.mockReturnValue(of(void 0));
    repoMock.getAllByTenant.mockReturnValue(
      of([{ id: 'r2', keyName: 'Auditor', name: 'Auditor Interno' }])
    );
    const onSuccess = vi.fn();

    const facade = TestBed.inject(RolFacade);
    facade.save({ keyName: 'Auditor', esName: 'Auditor Interno', enName: 'Auditor' }, 'r2', onSuccess);

    expect(repoMock.update).toHaveBeenCalledWith('r2', {
      newKeyName: 'Auditor',
      translations: { es: 'Auditor Interno', en: 'Auditor' },
    });
    expect(onSuccess).toHaveBeenCalled();
  });

  it('sets formError on failure', () => {
    repoMock.create.mockReturnValue(throwError(() => new Error('Error de rol')));
    const facade = TestBed.inject(RolFacade);

    facade.save({ keyName: 'Supervisor', esName: 'Supervisor', enName: '' }, null, vi.fn());
    expect(facade.formError()).toBe('Error de rol');
  });
});
