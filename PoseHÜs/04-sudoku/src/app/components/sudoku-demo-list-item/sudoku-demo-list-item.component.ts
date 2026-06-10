import { Component, input } from '@angular/core';
import { SudokuTableComponent } from '../sudoku-table/sudoku-table.component';
import { SudokuBoard } from '../../models/sudoku-board.model';

@Component({
  selector: 'app-sudoku-demo-list-item',
  imports: [SudokuTableComponent],
  templateUrl: './sudoku-demo-list-item.component.html',
  styleUrl: './sudoku-demo-list-item.component.css'
})
export class SudokuDemoListItemComponent {
  readonly sudoku = input.required<SudokuBoard>();
  expanded: boolean = false;

  public onButtonClick(): void {
    this.expanded = !this.expanded;
  }
}
