import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { Add } from './add/add';
import { Div } from './div/div';

export const routes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'add', component: Add },
  { path: 'div', component: Div }
];
