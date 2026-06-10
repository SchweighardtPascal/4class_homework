import { TestBed } from '@angular/core/testing';

import { ConnectFourDataService } from './connect-four-data.service';

describe('DataService', () => {
  let service: ConnectFourDataService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ConnectFourDataService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
