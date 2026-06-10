import { Component, input, output } from '@angular/core';
import { SudokuCellComponent, CellClickEvent } from '../sudoku-cell/sudoku-cell.component';

export interface HighlightedCell {
  row: number;
  col: number;
}

@Component({
  selector: 'app-sudoku-table',
  standalone: true,
  imports: [SudokuCellComponent],
  templateUrl: './sudoku-table.component.html',
  styleUrl: './sudoku-table.component.css'
})
export class SudokuTableComponent {
  readonly board = input.required<string[][]>();
  readonly highlightedCells = input<HighlightedCell[]>([]);

  readonly cellClick = output<CellClickEvent>();

  getColumnLetter(col: number): string {
    return String.fromCharCode(65 + col);
  }

  isHighlighted(row: number, col: number): boolean {
    return this.highlightedCells().some(
      cell => cell.row === row && cell.col === col
    );
  }

  onCellClick(event: CellClickEvent): void {
    this.cellClick.emit(event);
  }
}
