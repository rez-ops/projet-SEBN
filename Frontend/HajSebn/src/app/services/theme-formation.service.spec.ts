import { TestBed } from '@angular/core/testing';

import { ThemeFormationService } from './theme-formation.service';

describe('ThemeFormationService', () => {
  let service: ThemeFormationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ThemeFormationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
