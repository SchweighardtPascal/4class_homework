export class TicTacToe {

  public boardContent!: number[][];
  private _currentPlayer!: number;
  private _winner: number = 0;

  /**
   *
   */
  constructor() {
    this.restart();
  }

  public set(col: number, row: number): void {
    if (this._winner !== 0) {
      return;
    }
    if (this.boardContent[row][col] === 0) {
      this.boardContent[row][col] = this._currentPlayer;
      this._currentPlayer = this._currentPlayer === 1 ? 2 : 1;
    }
    this._winner = this.checkWinner();
  }
  checkWinner(): number {
    // check rows
    for (let row = 0; row < 3; row++) {
      const first = this.boardContent[row][0];
      if (first !== 0 &&
        this.boardContent[row][1] === first &&
        this.boardContent[row][2] === first) {
        return first;
      }
    }
    // check columns
    for (let col = 0; col < 3; col++) {
      const first = this.boardContent[0][col];
      if (first !== 0 &&
        this.boardContent[1][col] === first &&
        this.boardContent[2][col] === first) {
        return first;
      }
    }
    // check diagonals
    const center = this.boardContent[1][1];
    if (center !== 0 &&
      this.boardContent[0][0] === center &&
      this.boardContent[2][2] === center) {
      return center;
    }
    if (center !== 0 &&
      this.boardContent[0][2] === center &&
      this.boardContent[2][0] === center) {
      return center;
    }
    return 0;
  }

  /**
 * Gets the winner (1 or 2) or 0 if there is no winner yet.
 */
  public get winner(): number {
    return this._winner;
  }

  public get currentPlayer(): number {
    return this._currentPlayer;
  }
  /**
 * Resets game to its original state.
 */
  public restart(): void {
    this.boardContent = [
      [0, 0, 0],
      [0, 0, 0],
      [0, 0, 0],
    ];
    this._currentPlayer = Math.floor(Math.random() * 2) + 1;
    this._winner = 0;
  }
}

