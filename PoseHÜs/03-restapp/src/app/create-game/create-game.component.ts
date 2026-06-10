import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DataService } from '../../services/data.service';
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Game } from '../../models/game.model';

@Component({
  selector: 'app-edit-game',
  imports: [ReactiveFormsModule],
  templateUrl: './create-game.component.html',
  styleUrl: './create-game.component.css'
})
export class CreateGameComponent implements OnInit {
  form!: FormGroup;
  submitted: WritableSignal<boolean> = signal(false);
  formStatus: WritableSignal<string> = signal('');

  ngOnInit(): void {
    this.form = new FormGroup(
      {
        id: new FormControl('', [Validators.required, Validators.min(1)]),
        name: new FormControl('', [Validators.required]),
        age: new FormControl(0, [Validators.required, Validators.min(1)]),
        minPlayers: new FormControl(1, [Validators.required, Validators.min(1)]),
        maxPlayers: new FormControl(1, [Validators.required, Validators.min(1)]),
      },
      { validators: minLessThanOrEqualMaxValidator('minPlayers', 'maxPlayers') }
    );
  }

  onSubmit() {
    this.submitted.set(true);
    if (this.form.invalid) {
      return;
    }

    const createdGame: Game = this.form.getRawValue();
    this.gameService.postGame(createdGame).subscribe({
      next: () => alert(`Succesfully added game ${createdGame.name}`),
      error: () => alert(`Failed to added game ${createdGame.name}`)
    });
  }

  constructor(private readonly gameService: DataService) { }
}

export function minLessThanOrEqualMaxValidator(minKey: string, maxKey: string): ValidatorFn {
  return (formGroup: AbstractControl): ValidationErrors | null => {
    const min = formGroup.get(minKey)?.value;
    const max = formGroup.get(maxKey)?.value;

    return min <= max ? null : { minGreaterThanMax: true };
  };
}
