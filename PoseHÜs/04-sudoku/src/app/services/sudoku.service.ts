import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { ServerInfoDto } from '../models/server-info-dto';
import { SudokuSolvedDto } from '../models/sudoku-solved-dto';
import { SudokuBoard, boardToQueryString } from '../models/sudoku-board.model';

const httpOptions = {
  headers: new HttpHeaders({
    'Content-Type': 'application/json'
  })
};

@Injectable({
  providedIn: 'root'
})
export class SudokuService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://h-aitenbichler.cloud.htl-leonding.ac.at/sudokusolve/api';

  getServerInfo(): Observable<ServerInfoDto> {
    return this.http.get<ServerInfoDto>(`${this.apiUrl}/info`)
      .pipe(catchError(this.handleError));
  }

  analyzeSudoku(board: SudokuBoard): Observable<SudokuSolvedDto> {
    const url = `${this.apiUrl}/sudoku${boardToQueryString(board)}`;

    return this.http.get<SudokuSolvedDto>(url, httpOptions).pipe(
      map(response => {
        if (!response || !Array.isArray(response.field)) {
          throw new Error('Invalid response from server');
        }
        return response;
      }),
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An unknown error occurred';

    if (error.error instanceof ErrorEvent) {
      errorMessage = `Client Error: ${error.error.message}`;
    } else {
      if (error.status === 0) {
        errorMessage = 'Cannot connect to server';
      } else if (error.status === 404) {
        errorMessage = 'API endpoint not found';
      } else if (error.status >= 500) {
        errorMessage = 'Server error occurred';
      } else {
        errorMessage = `Error: ${error.status} - ${error.message}`;
      }
    }

    console.error('Sudoku Service Error:', error);
    return throwError(() => new Error(errorMessage));
  }
}
