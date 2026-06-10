import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Calculator } from '../calculator';
import { RomanCheck } from '../async-validator';

@Component({
  selector: 'app-add',
  imports: [ReactiveFormsModule, RomanCheck],
  templateUrl: './add.html',
  styleUrl: './add.css',
})
export class Add {
  private readonly formBuilder = inject(FormBuilder);
  private readonly calculatorService = inject(Calculator);
  readonly result = signal<string | null>(null);
  readonly error = signal<string>('')

  addForm: FormGroup;

  constructor() {
    this.addForm = this.formBuilder.group({
      number1: [''],
      number2: [''],
    });
  }

  onSubmit() {
    if (this.addForm.valid) {
      const { number1, number2 } = this.addForm.value;
      this.result.set(null);
      this.error.set('')

      this.calculatorService.add(number1, number2).subscribe({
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
