import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ListOperateurComponent } from './list-operateur.component';

describe('ListOperateurComponent', () => {
  let component: ListOperateurComponent;
  let fixture: ComponentFixture<ListOperateurComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ListOperateurComponent]
    });
    fixture = TestBed.createComponent(ListOperateurComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
