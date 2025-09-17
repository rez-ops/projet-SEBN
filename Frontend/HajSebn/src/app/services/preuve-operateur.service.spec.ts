import { TestBed } from '@angular/core/testing';

import { PreuveOperateurService } from './preuve-operateur.service';

describe('PreuveOperateurService', () => {
  let service: PreuveOperateurService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PreuveOperateurService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
