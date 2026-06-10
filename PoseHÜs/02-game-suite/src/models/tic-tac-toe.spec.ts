import { TicTacToe } from './tic-tac-toe';

describe('TicTacToe', () => {
  it('should create an instance', () => {
    expect(new TicTacToe()).toBeTruthy();
  });
  const board = new TicTacToe();
  it('should have a board content', () => {
    expect(board.boardContent).toBeTruthy();
    expect(board.boardContent.length).toBe(3);
    expect(board.boardContent[0].length).toBe(3);
  });
  it('should have a current player', () => {
    expect(board.currentPlayer).toBeTruthy();
  });
  it('should have no winner yet', () => {
    expect(board.winner).toBe(0);
  });
});

describe('TicTacToe interactions', () => {
  const board = new TicTacToe();
  const currentPlayer = board.currentPlayer;
  board.set(0, 0);
  it('should have a different current player', () => {
    expect(board.currentPlayer).not.toBe(currentPlayer);
  });
  it('should have player on board content (0,0)', () => {
    expect(board.boardContent[0][0]).toBe(currentPlayer);
  });
  it('should not allow player to play on same cell', () => {
    board.set(0, 0);
    expect(board.boardContent[0][0]).toBe(currentPlayer);
  });
  it('should have a winner for row 0', () => {
    // other in col 0, row 1
    board.set(0, 1);
    // player in col 1, row 0
    board.set(1, 0);
    // other in col 0, row 2
    board.set(0, 2);
    // player in col 2, row 0
    board.set(2, 0);
    expect(board.winner).toBe(currentPlayer);
  });

});

describe('TicTacToe check columns', () => {
  const board = new TicTacToe();
  const player = board.currentPlayer;

  // this
  board.set(1, 0);
  // other
  board.set(0, 0);
  // this
  board.set(1, 1);
  //other
  board.set(0, 2);
  // this
  board.set(1, 2);
  it('should have a winner for rows in column 1', () => {
    expect(board.winner).toBe(player);
  });
});

describe('TicTacToe check diagonals', () => {
  const board = new TicTacToe();
  const player = board.currentPlayer;

  // this
  board.set(0, 0);
  // other
  board.set(0, 1);
  // this
  board.set(1, 1);
  //other
  board.set(0, 2);
  // this
  board.set(2, 2);
  it('should have a winner for diagonal top left to bottom right', () => {
    expect(board.winner).toBe(player);
  });
});
