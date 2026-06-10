export class ConnectFour {
  public _boardContent!: number[][];
  private _currentPlayer!: number;
  private _winner: number = 0;

  constructor() {
    this.restart();
  }

  public get boardContent(): number[][] {
    return this._boardContent;
  }

  public get currentPlayer(): number {
    return this._currentPlayer;
  }

  /**
   * Gets the winner (1 or 2) or returns 0 if there is now winner yet or -1 for a draw
   */
  public get winner(): number {
    return this._winner;
  }

  public set(col: number): void {
    if(this._winner !== 0){
      return;
    }

    for (let row = this._boardContent.length - 1; row >= 0; row--) {
      if (this._boardContent[row][col] === 0) {
        this._boardContent[row][col] = this._currentPlayer;
        this._currentPlayer = this._currentPlayer === 1 ? 2 : 1;
        break;
      }
    }
    this._winner = this.checkWinner();
  }

  /**
   * Gets the player on the point (col, row) (1 or 2) or returns 0 for an unoccupied postion
   */
  public get(col: number, row: number): number {
    return this._boardContent[row][col];
  }

  /**
   * Checks the current board for a winner.
   **/
  private checkWinner(): number {
    const rows = this._boardContent.length;
    const cols = this._boardContent[0].length;

    const checkLine = (a: number, b: number, c: number, d: number): number => {
      return a !== 0 && a === b && a === c && a === d ? a : 0;
    };

    for (let row = 0; row < rows; row++) {
      for (let col = 0; col < cols; col++) {
        const cell = this._boardContent[row][col];
        if (cell === 0) continue;

        if (col + 3 < cols) {
          const winner = checkLine(
            cell,
            this._boardContent[row][col + 1],
            this._boardContent[row][col + 2],
            this._boardContent[row][col + 3]
          );
          if (winner) return winner;
        }

        if (row + 3 < rows) {
          const winner = checkLine(
            cell,
            this._boardContent[row + 1][col],
            this._boardContent[row + 2][col],
            this._boardContent[row + 3][col]
          );
          if (winner) return winner;
        }

        if (row + 3 < rows && col + 3 < cols) {
          const winner = checkLine(
            cell,
            this._boardContent[row + 1][col + 1],
            this._boardContent[row + 2][col + 2],
            this._boardContent[row + 3][col + 3]
          );
          if (winner) return winner;
        }

        if (row + 3 < rows && col - 3 >= 0) {
          const winner = checkLine(
            cell,
            this._boardContent[row + 1][col - 1],
            this._boardContent[row + 2][col - 2],
            this._boardContent[row + 3][col - 3]
          );
          if (winner) return winner;
        }
      }
    }

    const isFull = this._boardContent.every(row =>
      row.every(cell => cell !== 0)
    );
    if (isFull) return -1;

    return 0;
  }


  /**
   * Resets the game to its original state
   */
  public restart() {
    this._boardContent = [];
    for (let row: number = 0; row < 6; row++) {
      const row_arr: number[] = [];
      for (let col: number = 0; col < 7; col++) {
        row_arr.push(0);
      }
      this._boardContent.push(row_arr);
    }

    this._currentPlayer = 1;
    this._winner = 0;
  }
}
