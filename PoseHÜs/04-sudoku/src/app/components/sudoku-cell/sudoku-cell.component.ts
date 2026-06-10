import { Component, input, output } from '@angular/core';

export interface CellClickEvent {
  row: number;
  col: number;
  value: string;
}

@Component({
  selector: 'app-sudoku-cell',
  standalone: true,
  templateUrl: './sudoku-cell.component.html',
  styleUrl: './sudoku-cell.component.css'
})
export class SudokuCellComponent {
  readonly value = input.required<string>();
  readonly col = input.required<number>();
  readonly row = input.required<number>();
  readonly highlighted = input<boolean>(false);
  readonly disabled = input<boolean>(false);

  readonly cellClick = output<CellClickEvent>();

  onClick(): void {
    if (!this.disabled() && this.highlighted()) {
      this.cellClick.emit({
        row: this.row(),
        col: this.col(),
        value: this.value()
      });
    }
  }
}
