import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LoginPageComponent } from './login-page.component';
import { ContactService } from '../../services/contact-service';

describe('LoginPageComponent', () => {
  let component: LoginPageComponent;
  let fixture: ComponentFixture<LoginPageComponent>;
  let contactService: jasmine.SpyObj<ContactService>;

  beforeEach(async () => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'login',
    ]);

    await TestBed.configureTestingModule({
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [LoginPageComponent],
      providers: [{ provide: ContactService, useValue: contactService }],
    }).compileComponents();

    fixture = TestBed.createComponent(LoginPageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('starts with an invalid form', () => {
    expect(component.loginForm.valid).toBeFalse();
  });

  it('submits the credentials to the service', () => {
    component.loginForm.setValue({
      email: 'jan@test.com',
      password: 'secret',
    });

    component.onSubmit();

    expect(contactService.login).toHaveBeenCalledWith({
      email: 'jan@test.com',
      password: 'secret',
    });
  });
});
