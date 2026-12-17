import { TestBed } from '@angular/core/testing';
import { FormBuilder } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { throwError } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { LoginPage } from './login-page';

it('distinguishes a cancelled account from an ordinary blocked account', () => {
  let code = 'account_cancelled';
  TestBed.configureTestingModule({providers:[FormBuilder,
    {provide:Router,useValue:{}},{provide:ActivatedRoute,useValue:{}},
    {provide:AuthService,useValue:{login:()=>throwError(()=>new HttpErrorResponse({status:403,error:{code}}))}},
  ]});
  const page = TestBed.runInInjectionContext(()=>new LoginPage());
  page.form.setValue({email:'cancelled@example.test',password:'test-password'});
  page.submit();
  expect(page.error()).toBe('Your account has been cancelled. · 您的账户已注销。');
  code = 'AccountInactive';
  page.submit();
  expect(page.error()).not.toContain('cancelled');
});
