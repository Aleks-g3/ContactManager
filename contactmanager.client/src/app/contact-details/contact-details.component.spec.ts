import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, Router } from '@angular/router';
import { DateAdapter } from '@angular/material/core';
import { of } from 'rxjs';
import { ContactDetailsComponent } from './contact-details.component';
import { ContactService } from '../../services/contact-service';
import { Contact } from '../../entities/contact';
import { CategoryEnum } from '../../entities/category';
import { SubCategoryEnum } from '../../entities/sub-category';

describe('ContactDetailsComponent', () => {
  let component: ContactDetailsComponent;
  let fixture: ComponentFixture<ContactDetailsComponent>;
  let contactService: jasmine.SpyObj<ContactService>;

  const contact: Contact = {
    id: 'contact-1',
    name: 'Jan',
    surname: 'Kowalski',
    category: CategoryEnum.Private,
    subCategory: SubCategoryEnum.Client,
    otherSubCategory: null,
    birthDate: '2000-01-01',
    email: 'jan@test.com',
    phoneNumber: '123456789',
  };

  beforeEach(async () => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'getContactById',
      'update',
      'delete',
    ]);
    contactService.getContactById.and.returnValue(of(contact));

    await TestBed.configureTestingModule({
      declarations: [ContactDetailsComponent],
      providers: [
        { provide: ContactService, useValue: contactService },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: { paramMap: convertToParamMap({ id: contact.id }) },
          },
        },
        { provide: Router, useValue: {} },
        {
          provide: DateAdapter,
          useValue: { parse: () => new Date('2000-01-01') },
        },
      ],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();

    fixture = TestBed.createComponent(ContactDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads the contact from the route id and patches the form', () => {
    expect(contactService.getContactById).toHaveBeenCalledWith({
      id: contact.id,
    });
    expect(component.contact).toEqual(contact);
    expect(component.contactForm.get('name')?.value).toBe('Jan');
  });

  it('submits an update for the loaded contact', () => {
    component.contactForm.patchValue({
      name: 'Jan',
      surname: 'Nowak',
      category: CategoryEnum.Business,
      subCategory: SubCategoryEnum.Boss,
      otherSubCategory: null,
      phoneNumber: '999999999',
      email: 'jan@test.com',
      birthDate: '2000-01-01',
    });

    component.onSubmit();

    expect(contactService.update).toHaveBeenCalledWith(
      jasmine.objectContaining({
        id: contact.id,
        surname: 'Nowak',
        category: CategoryEnum.Business,
      }),
    );
  });

  it('deletes the loaded contact', () => {
    component.onDelete();

    expect(contactService.delete).toHaveBeenCalledWith({ id: contact.id });
  });
});
