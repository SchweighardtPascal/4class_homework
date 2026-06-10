import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { GamesComponent } from './games/games.component';
import { EditGameComponent } from './edit-game/edit-game.component';
import { CreateGameComponent } from './create-game/create-game.component';

export const routes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'games', component: GamesComponent },
  { path: 'games/:id', component: EditGameComponent },
  { path: 'create-game', component: CreateGameComponent },
  { path: '**', redirectTo: '/home' }
];
