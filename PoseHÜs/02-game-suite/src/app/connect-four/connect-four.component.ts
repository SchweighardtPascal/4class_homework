import {Component, OnDestroy, OnInit} from '@angular/core';
import {ConnectFour} from '../../models/connect-four';
import {ConnectFourDataService} from '../../services/connect-four-data.service';
import {PlayerIntoColor} from './pipes.pipe';

@Component({
  selector: 'app-connect-four',
  templateUrl: './connect-four.component.html',
  styleUrls: ['./connect-four.component.css'],
  imports: [PlayerIntoColor]
})
export class ConnectFourComponent implements OnInit, OnDestroy {
  board: ConnectFour;

  constructor(private dataService: ConnectFourDataService) {
    this.board = this.dataService.board;
  }

  ngOnInit(): void {
    console.log('TicTacToeComponent initialized');
  }

  ngOnDestroy(): void {
    console.log('TicTacToeComponent destroyed');
  }

  
}
