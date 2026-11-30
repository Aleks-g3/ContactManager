import { TestBed } from '@angular/core/testing';
import {
  HttpClientTestingModule,
  HttpTestingController,
} from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { ContactService } from './contact-service';
import { UpdateForm } from '../entities/update-form';
import { CategoryEnum } from '../entities/category';
import { SubCategoryEnum } from '../entities/sub-category';

describe('ContactService', () => {
  let service: ContactService;
  let http: HttpTestingController;
  let router: jasmine.SpyObj<Router>;

  const updateForm: UpdateForm = {
    id: 'contact-1',
    email: 'jan@test.com',
    name: 'Jan',
    surname: 'Kowalski',
    phoneNumber: '123456789',
    category: CategoryEnum.Private,
    subCategory: SubCategoryEnum.Client,
    otherSubCategory: null,
    birthDate: '2000-01-01',
  };

  beforeEach(() => {
    localStorage.clear();
    router = jasmine.createSpyObj<Router>('Router', ['navigate']);

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [{ provide: Router, useValue: router }],
    });

    service = TestBed.inject(ContactService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('stores the access token and navigates home after login', () => {
    service.login({ email: 'jan@test.com', password: 'secret' });

    const request = http.expectOne('/login');
    expect(request.request.method).toBe('POST');
    request.flush(JSON.stringify({ accessToken: 'token-123' }));

    expect(localStorage.getItem('token')).toBe('token-123');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });

  it('does not navigate when the login response is malformed', () => {
    spyOn(console, 'error');

    service.login({ email: 'jan@test.com', password: 'secret' });
    http.expectOne('/login').flush('not-json');

    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('navigates to contacts after a successful registration', () => {
    service.register({
      email: 'jan@test.com',
      password: 'secret',
      name: 'Jan',
      surname: 'Kowalski',
      phoneNumber: '123456789',
      category: CategoryEnum.Private,
      subCategory: SubCategoryEnum.Client,
      otherSubCategory: null,
      birthDate: '2000-01-01',
    });

    http.expectOne('/register').flush('');

    expect(router.navigate).toHaveBeenCalledWith(['/contacts']);
  });

  it('navigates to contacts after a successful update', () => {
    service.update(updateForm);

    http.expectOne('/update').flush('');

    expect(router.navigate).toHaveBeenCalledWith(['/contacts']);
  });

  it('does not navigate when the update fails', () => {
    spyOn(console, 'error');

    service.update(updateForm);
    http.expectOne('/update').flush('', {
      status: 500,
      statusText: 'Server Error',
    });

    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('clears the token on logout', () => {
    localStorage.setItem('token', 'token-123');

    service.logout();

    expect(localStorage.getItem('token')).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/contacts']);
  });

  it('reports login state and token from localStorage', () => {
    expect(service.isLoggedIn()).toBeFalse();

    localStorage.setItem('token', 'token-123');

    expect(service.isLoggedIn()).toBeTrue();
    expect(service.getToken()).toBe('token-123');
  });

  it('requests a contact by id with POST', () => {
    service.getContactById({ id: 'contact-1' }).subscribe();

    const request = http.expectOne('/getById');
    expect(request.request.method).toBe('POST');

    request.flush({ id: 'contact-1' });
  });
});
