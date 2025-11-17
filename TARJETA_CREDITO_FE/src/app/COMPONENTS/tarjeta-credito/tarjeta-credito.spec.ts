import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TARJETACREDITO } from './tarjeta-credito';

describe('TARJETACREDITO', () => {
  let component: TARJETACREDITO;
  let fixture: ComponentFixture<TARJETACREDITO>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TARJETACREDITO]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TARJETACREDITO);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
