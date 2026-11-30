import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { ContactListComponent } from './contact-list.component';
import { ContactService } from '../../services/contact-service';

describe('ContactListComponent', () => {
  let component: ContactListComponent;
  let fixture: ComponentFixture<ContactListComponent>;
  let contactService: jasmine.SpyObj<ContactService>;

  beforeEach(async () => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'getContacts',
      'isLoggedIn',
    ]);
    contactService.getContacts.and.returnValue(
      of([{ id: '1', name: 'Jan', surname: 'Kowalski', email: 'jan@test.com' }]),
    );

    await TestBed.configureTestingModule({
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [ContactListComponent],
      providers: [{ provide: ContactService, useValue: contactService }],
    }).compileComponents();

    fixture = TestBed.createComponent(ContactListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('exposes the contacts returned by the service', (done) => {
    component.contacts$.subscribe((contacts) => {
      expect(contacts.length).toBe(1);
      expect(contacts[0].name).toBe('Jan');
      done();
    });
  });

  it('delegates isLoggedIn to the service', () => {
    contactService.isLoggedIn.and.returnValue(true);

    expect(component.isLoggedIn).toBeTrue();
  });
});
