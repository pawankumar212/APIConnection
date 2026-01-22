import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { routgurdGuard } from './routgurd.guard';

describe('routgurdGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) => 
      TestBed.runInInjectionContext(() => routgurdGuard(...guardParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({});
  });

  it('should be created', () => {
    expect(executeGuard).toBeTruthy();
  });
});
