import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Calculator, DivisionDto } from '../calculator';
import { RomanCheck } from '../async-validator';

@Component({
  selector: 'app-div',
  imports: [ReactiveFormsModule, RomanCheck],
  templateUrl: './div.html',
  styleUrl: './div.css',
})
export class Div {
  private readonly formBuilder = inject(FormBuilder);
  private readonly calculatorService = inject(Calculator);
  readonly result = signal<DivisionDto | null>(null);
  readonly error = signal<string>('')

  divForm: FormGroup;

  constructor() {
    this.divForm = this.formBuilder.group({
      number1: [''],
      number2: [''],
    });
  }

  onSubmit() {
    if (this.divForm.valid) {
      const { number1, number2 } = this.divForm.value;
      this.result.set(null);
      this.error.set('')

      this.calculatorService.div(number1, number2).subscribe({
        next: result => {
          this.result.set(result);
        },
        error: err => {
          this.error.set(err);
        }
      });
    }
  }

}
