import { Injectable } from "@angular/core";
import { SudokuBoard, createSudokuBoard } from "../models/sudoku-board.model";
import { DEMO_BOARDS } from "../fixtures/demo-boards.fixture";

@Injectable({ providedIn: 'root' })
export class SudokuDemoService {
  getDemoBoards(): SudokuBoard[] {
    return DEMO_BOARDS.map(demo => createSudokuBoard(demo.title, demo.cells));
  }

  getDefaultBoard(): SudokuBoard {
    return createSudokuBoard('Default Board', [
      "1, ,8,5, , ,2,3,4",
      "5, , ,3, ,2,1,7,8",
      " , , ,8, , ,5,6,9",
      "8, , ,6, ,5,7,9,3",
      " , ,5,9, , ,4,8,1",
      "3, , , , ,8,6,5,2",
      "9,8, ,2, ,6,3,1, ",
      " , , , , , ,8, , ",
      " , , ,7,8, ,9, , "
    ]);
  }
}
