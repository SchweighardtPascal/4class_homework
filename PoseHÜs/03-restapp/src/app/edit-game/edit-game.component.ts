import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DataService } from '../../services/data.service';
import { ActivatedRoute } from '@angular/router';
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Game } from '../../models/game.model';

@Component({
  selector: 'app-edit-game',
  imports: [ReactiveFormsModule],
  templateUrl: './edit-game.component.html',
  styleUrl: './edit-game.component.css'
})
export class EditGameComponent implements OnInit {
  form!: FormGroup;
  submitted: WritableSignal<boolean> = signal(false);
  formStatus: WritableSignal<string> = signal('');
  private gameId = 0;

  ngOnInit(): void {
    this.gameId = Number(this.routeSnapshot.snapshot.paramMap.get('id'))

    this.form = new FormGroup(
      {
        id: new FormControl({ value: this.gameId, disabled: true }),
        name: new FormControl('', [Validators.required]),
        age: new FormControl(0, [Validators.required, Validators.min(1)]),
        minPlayers: new FormControl(1, [Validators.required, Validators.min(1)]),
        maxPlayers: new FormControl(1, [Validators.required, Validators.min(1)]),
      },
      { validators: minLessThanOrEqualMaxValidator('minPlayers', 'maxPlayers') }
    );


    this.gameService.getGameById(this.gameId).subscribe((game) => {
      console.log(game)
      console.log(this.form.invalid)
      this.form.patchValue(game);
    });
  }

  onSubmit() {
    this.submitted.set(true);
    if (this.form.invalid) {
      return;
    }

    const updatedGame: Game = this.form.getRawValue();
    this.gameService.updateGameById(updatedGame).subscribe({
      next: () => alert(`Succesfully updated game ${updatedGame.name}`),
      error: () => alert(`Failed to update game ${updatedGame.name}`)
    });
  }

  constructor(
    private readonly gameService: DataService,
    private readonly routeSnapshot: ActivatedRoute) { }
}

export function minLessThanOrEqualMaxValidator(minKey: string, maxKey: string): ValidatorFn {
  return (formGroup: AbstractControl): ValidationErrors | null => {
    const min = formGroup.get(minKey)?.value;
    const max = formGroup.get(maxKey)?.value;

    return min <= max ? null : { minGreaterThanMax: true };
  };
}
