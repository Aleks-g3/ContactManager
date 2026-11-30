import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ContactAddComponent } from './contact-add.component';
import { ContactService } from '../../services/contact-service';
import { CategoryEnum } from '../../entities/category';
import { SubCategoryEnum } from '../../entities/sub-category';

describe('ContactAddComponent', () => {
  let component: ContactAddComponent;
  let fixture: ComponentFixture<ContactAddComponent>;
  let contactService: jasmine.SpyObj<ContactService>;

  beforeEach(async () => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'register',
    ]);

    await TestBed.configureTestingModule({
      declarations: [ContactAddComponent],
      providers: [{ provide: ContactService, useValue: contactService }],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();

    fixture = TestBed.createComponent(ContactAddComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('starts with an invalid form', () => {
    expect(component.contactForm.valid).toBeFalse();
  });

  it('submits the registration form', () => {
    component.contactForm.setValue({
      name: 'Jan',
      surname: 'Kowalski',
      category: CategoryEnum.Private,
      subCategory: null,
      otherSubCategory: null,
      phoneNumber: '123456789',
      email: 'jan@test.com',
      password: 'secret',
      birthDate: '2000-01-01',
    });

    component.onSubmit();

    expect(contactService.register).toHaveBeenCalledWith({
      name: 'Jan',
      surname: 'Kowalski',
      category: CategoryEnum.Private,
      subCategory: null,
      otherSubCategory: null,
      phoneNumber: '123456789',
      email: 'jan@test.com',
      password: 'secret',
      birthDate: '2000-01-01',
    });
  });

  it('resets the selected subcategory when the category changes', () => {
    component.onCategoryChange(CategoryEnum.Business);
    component.onSubCategoryChange(SubCategoryEnum.Client);

    component.onCategoryChange(CategoryEnum.Private);

    expect(component.selectedCategory).toBe(CategoryEnum.Private);
    expect(component.selectedSubCategory).toBeNull();
  });
});
