import { Component, inject, OnInit } from '@angular/core';
import { SudokuDemoService } from '../../services/sudoku-demo.service';
import { SudokuDemoListItemComponent } from '../sudoku-demo-list-item/sudoku-demo-list-item.component';
import { SudokuBoard } from '../../models/sudoku-board.model';

@Component({
  selector: 'app-sudoku-demo',
  imports: [SudokuDemoListItemComponent],
  templateUrl: './sudoku-demo.component.html',
  styleUrl: './sudoku-demo.component.css'
})
export class SudokuDemoComponent implements OnInit {
  private readonly demoService: SudokuDemoService = inject(SudokuDemoService);
  sudokus: SudokuBoard[] = [];

  public ngOnInit(): void {
    this.sudokus = this.demoService.getDemoBoards();
  }
}
