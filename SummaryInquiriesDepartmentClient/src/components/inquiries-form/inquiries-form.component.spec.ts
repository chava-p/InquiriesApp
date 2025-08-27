import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InquiriesFormComponent } from './inquiries-form.component';

describe('InquiriesFormComponent', () => {
  let component: InquiriesFormComponent;
  let fixture: ComponentFixture<InquiriesFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InquiriesFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InquiriesFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
