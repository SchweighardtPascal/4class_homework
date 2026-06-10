import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { SudokuService } from '../../services/sudoku.service';
import { SudokuDemoService } from '../../services/sudoku-demo.service';
import { SudokuTableComponent } from '../sudoku-table/sudoku-table.component';
import { CellClickEvent } from '../sudoku-cell/sudoku-cell.component';
import { SudokuSolvedDto } from '../../models/sudoku-solved-dto';
import { SudokuBoard, updateCell } from '../../models/sudoku-board.model';

interface Move {
  row: number,
  col: number,
  value: string
}

@Component({
  selector: 'app-sudoku-solver',
  standalone: true,
  imports: [SudokuTableComponent],
  templateUrl: './sudoku-solver.component.html',
  styleUrl: './sudoku-solver.component.css'
})
export class SudokuSolverComponent implements OnInit {
  private readonly solverService = inject(SudokuService);
  private readonly demoService = inject(SudokuDemoService);

  private board = signal<SudokuBoard>(this.demoService.getDefaultBoard());
  private moves = signal<Move[]>([]);
  highlightedCells = signal<{ row: number, col: number }[]>([]);
  error = signal<string | null>(null);

  readonly displayBoard = computed(() => {
    const displayBoard = this.board().cells;

    this.moves().forEach(move => {
      displayBoard[move.row][move.col] = move.value;
    });

    return displayBoard;
  })

  ngOnInit(): void {
    this.analyzeBoard();
  }

  onCellClick(event: CellClickEvent): void {
    const value = event.value.split(',')[0]?.trim();

    if (value) {
      this.board.update(current => updateCell(current, event.row, event.col, value));
      this.analyzeBoard();
    }
  }

  private analyzeBoard(): void {
    this.error.set(null);

    this.solverService.analyzeSudoku(this.board()).subscribe({
      next: (dto: SudokuSolvedDto) => {
        console.log(dto)
        const { moves, highlighted } = this.processSolution(dto)
        this.moves.set(moves);
        this.highlightedCells.set(highlighted);
      },
      error: (error: Error) => {
        this.error.set(error.message);
      }
    });
  }


  private processSolution(dto: SudokuSolvedDto): {
    moves: Move[],
    highlighted: { row: number, col: number }[]
  } {
    const highlighted: { row: number, col: number }[] = [];
    const moves: Move[] = [];

    dto.field?.forEach(field => {
      if (field.row !== undefined && field.col !== undefined && field.possible && field.possible.length != 0) {
        moves.push({ row: field.row, col: field.col, value: field.possible.join(",") });
        if (field.possible.length === 1) {
          highlighted.push({ row: field.row, col: field.col });
        }
      }
    });

    return { moves, highlighted };
  }
}
