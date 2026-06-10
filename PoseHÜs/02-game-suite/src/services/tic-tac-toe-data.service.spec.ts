import { TestBed } from '@angular/core/testing';

import { TicTacToeDataService } from './tic-tac-toe-data.service';

describe('DataService', () => {
  let service: TicTacToeDataService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TicTacToeDataService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
