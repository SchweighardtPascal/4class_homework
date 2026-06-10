import { Injectable } from '@angular/core';
import { ConnectFour } from '../models/connect-four';

@Injectable({
  providedIn: 'root'
})
export class ConnectFourDataService {

  constructor() { }

  board: ConnectFour = new ConnectFour();
}

