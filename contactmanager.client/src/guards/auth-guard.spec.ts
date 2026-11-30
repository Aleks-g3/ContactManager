import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { AuthGuard } from './auth-guard';
import { ContactService } from '../services/contact-service';

describe('AuthGuard', () => {
  let contactService: jasmine.SpyObj<ContactService>;
  let router: jasmine.SpyObj<Router>;

  beforeEach(() => {
    contactService = jasmine.createSpyObj<ContactService>('ContactService', [
      'isLoggedIn',
    ]);
    router = jasmine.createSpyObj<Router>('Router', ['navigate']);

    TestBed.configureTestingModule({
      providers: [
        { provide: ContactService, useValue: contactService },
        { provide: Router, useValue: router },
      ],
    });
  });

  it('allows navigation when the user is logged in', () => {
    contactService.isLoggedIn.and.returnValue(true);

    const result = TestBed.runInInjectionContext(() =>
      AuthGuard({} as never, {} as never),
    );

    expect(result).toBeTrue();
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('redirects to login and blocks navigation when logged out', () => {
    contactService.isLoggedIn.and.returnValue(false);

    const result = TestBed.runInInjectionContext(() =>
      AuthGuard({} as never, {} as never),
    );

    expect(result).toBeFalse();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
