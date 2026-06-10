import { Routes } from '@angular/router';
import { ServerInfoComponent } from './components/server-info/server-info.component';
import { SudokuDemoComponent } from './components/sudoku-demo/sudoku-demo.component';
import { SudokuSolverComponent } from './components/sudoku-solver/sudoku-solver.component';

export const routes: Routes = [
  { path: 'demo', component: SudokuDemoComponent },
  { path: 'solve', component: SudokuSolverComponent },
  { path: 'serverinfo', component: ServerInfoComponent },
  { path: '', redirectTo: '/solve', pathMatch: 'full' }
];
