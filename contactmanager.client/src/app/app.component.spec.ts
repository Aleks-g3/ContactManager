import { NO_ERRORS_SCHEMA } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { AppComponent } from './app.component';
import { ContactService } from '../services/contact-service';

describe('AppComponent', () => {
  let contactService: jasmine.SpyObj<ContactService>;

  beforeEach(async () => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'logout',
      'isLoggedIn',
    ]);

    await TestBed.configureTestingModule({
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [AppComponent],
      providers: [{ provide: ContactService, useValue: contactService }],
    }).compileComponents();
  });

  it('delegates isLoggedIn to the service', () => {
    contactService.isLoggedIn.and.returnValue(true);

    const fixture = TestBed.createComponent(AppComponent);

    expect(fixture.componentInstance.isLoggedIn).toBeTrue();
  });

  it('delegates logout to the service', () => {
    const fixture = TestBed.createComponent(AppComponent);

    fixture.componentInstance.logout();

    expect(contactService.logout).toHaveBeenCalled();
  });
});
