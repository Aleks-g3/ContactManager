import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { UpdatePasswordComponent } from './update-password.component';
import { ContactService } from '../../services/contact-service';

describe('UpdatePasswordComponent', () => {
  let component: UpdatePasswordComponent;
  let fixture: ComponentFixture<UpdatePasswordComponent>;
  let contactService: jasmine.SpyObj<ContactService>;

  beforeEach(async () => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'updatePassword',
    ]);

    await TestBed.configureTestingModule({
      declarations: [UpdatePasswordComponent],
      providers: [
        { provide: ContactService, useValue: contactService },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: { paramMap: convertToParamMap({ id: 'contact-1' }) },
          },
        },
      ],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();

    fixture = TestBed.createComponent(UpdatePasswordComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('does nothing when the form is empty', () => {
    component.onSubmit();

    expect(contactService.updatePassword).not.toHaveBeenCalled();
  });

  it('submits the new password for the routed contact', () => {
    component.contactForm.setValue({
      password: 'old-secret',
      newPassword: 'new-secret',
    });

    component.onSubmit();

    expect(contactService.updatePassword).toHaveBeenCalledWith({
      id: 'contact-1',
      password: 'old-secret',
      newPassword: 'new-secret',
    });
  });
});
