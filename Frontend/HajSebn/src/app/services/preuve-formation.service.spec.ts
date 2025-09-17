import { TestBed } from '@angular/core/testing';

import { PreuveFormationService } from './preuve-formation.service';

describe('PreuveFormationService', () => {
  let service: PreuveFormationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PreuveFormationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
