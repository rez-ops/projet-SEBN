import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ListPreuvesComponent } from './list-preuves.component';

describe('ListPreuvesComponent', () => {
  let component: ListPreuvesComponent;
  let fixture: ComponentFixture<ListPreuvesComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ListPreuvesComponent]
    });
    fixture = TestBed.createComponent(ListPreuvesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
