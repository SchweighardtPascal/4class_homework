export interface SudokuBoard {
  title: string;
  cells: string[][];
}

export function createSudokuBoard(title: string, cells: string[]): SudokuBoard {
  return {
    title,
    cells: cells.map(row => row.split(',').map(cell => cell.trim()))
  };
}

export function updateCell(board: SudokuBoard, row: number, col: number, value: string): SudokuBoard {
  const newCells = board.cells.map((r, rowIdx) =>
    rowIdx === row
      ? r.map((cell, colIdx) => colIdx === col ? value : cell)
      : [...r]
  );
  return { ...board, cells: newCells };
}

export function boardToQueryString(board: SudokuBoard): string {
  return "?sudoku=" + board.cells.map(r => r.join(",")).join("&sudoku=");
}
