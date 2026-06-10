import { inject, Injectable } from '@angular/core';
import { environment } from '../environments/environment.development';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DivisionDto {
  quotient: string
  remainder: string
}

@Injectable({
  providedIn: 'root',
})
export class Calculator {
  private readonly apiUrl: string = environment.apiUrl;
  private readonly httpClient: HttpClient = inject(HttpClient);

  public add(number1: string, number2: string): Observable<string> {
    const params = new HttpParams()
      .set('number', number1)
      .set('number2', number2);

    return this.httpClient.get<string>(
      `${this.apiUrl}/add`,
      { params }
    )
  }

  public div(number1: string, number2: string): Observable<DivisionDto> {
    const params = new HttpParams()
      .set('number', number1)
      .set('number2', number2);

    return this.httpClient.get<DivisionDto>(
      `${this.apiUrl}/div`,
      { params }
    )
  }

  public isValid(number: string): Observable<boolean> {
    const params = new HttpParams().set('number', number);

    return this.httpClient.get<boolean>(
      `${this.apiUrl}/isValid`,
      { params }
    );
  }
}
