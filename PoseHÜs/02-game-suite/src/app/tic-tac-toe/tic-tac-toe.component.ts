import { CommonModule } from '@angular/common';

import { Component, OnDestroy, OnInit } from '@angular/core';
import { TicTacToeDataService } from '../../services/tic-tac-toe-data.service';
import { TicTacToe } from '../../models/tic-tac-toe';
import { PlayerIntoNamePipe, PlayerNameIntoToClassPipe } from './pipes.pipe';

@Component({
  selector: 'app-tic-tac-toe',
  templateUrl: './tic-tac-toe.component.html',
  styleUrls: ['./tic-tac-toe.component.css'],
  imports: [CommonModule, PlayerIntoNamePipe, PlayerNameIntoToClassPipe],
})
export class TicTacToeComponent implements OnInit, OnDestroy {
  board: TicTacToe;

  constructor(private dataService: TicTacToeDataService) {
    this.board = this.dataService.board;
  }

  ngOnInit(): void {
    console.log('TicTacToeComponent initialized');
  }

  ngOnDestroy(): void {
    console.log('TicTacToeComponent destroyed');
  }

  getCssClass(col: number, row: number): string {
    const playerNames = ['', 'X', 'O'];
    return `occupied-${playerNames[this.board.boardContent[row][col]]}`;
  }
}
