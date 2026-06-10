import { Directive, inject } from '@angular/core';
import {
  NG_ASYNC_VALIDATORS,
  AsyncValidator,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';
import { Observable, from, map } from 'rxjs';
import { Calculator } from './calculator';

@Directive({
  selector: '[appRomanCheck]',
  providers: [
    {
      provide: NG_ASYNC_VALIDATORS,
      useExisting: RomanCheck,
      multi: true
    }
  ]
})
export class RomanCheck implements AsyncValidator {
  private readonly calculatorService = inject(Calculator);

  validate(control: AbstractControl): Observable<ValidationErrors | null> {
    const value: string = control.value;
    return from(this.calculatorService.isValid(value)).pipe(
      map(result => (result ? null : { invalid: true }))
    );
  }
}

