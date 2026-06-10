import { Injectable } from '@angular/core';
import { TicTacToe } from '../models/tic-tac-toe';

@Injectable({
  providedIn: 'root'
})
export class TicTacToeDataService {

  constructor() { }

  board: TicTacToe = new TicTacToe();
}
