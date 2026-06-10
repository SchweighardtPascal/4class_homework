import { Routes } from '@angular/router';
import { TicTacToeComponent } from './tic-tac-toe/tic-tac-toe.component';
import { TetrisComponent } from './tetris/tetris.component';
import { ConnectFourComponent } from './connect-four/connect-four.component';
import { PacmanComponent } from './pacman/pacman.component';
import { PingPongComponent } from './ping-pong/ping-pong.component';
import { HomeComponent } from './home/home.component';

export const routes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'tic-tac-toe', component: TicTacToeComponent },
  { path: 'tetris', component: TetrisComponent },
  { path: 'connect-four', component: ConnectFourComponent },
  { path: 'pacman', component: PacmanComponent },
  { path: 'ping-pong', component: PingPongComponent },
  { path: '**', redirectTo: '/home' } 
];
