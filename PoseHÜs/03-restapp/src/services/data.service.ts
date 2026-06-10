import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Game } from '../models/game.model';

const httpOptions = {
  headers: new HttpHeaders({
    'Content-Type': 'application/json'
    //,'Authorization': 'my-auth-token'
  })
}
@Injectable({
  providedIn: 'root'
})
export class DataService {

  private apiUrl = "https://h-aitenbichler.cloud.htl-leonding.ac.at/restserver/game";

  constructor(private http: HttpClient) { }

  getGames(): Observable<Game[]> {
    return this.http.get<Game[]>(this.apiUrl, httpOptions)
  }

  getGameById(gameId: number): Observable<Game> {
    return this.http.get<Game>(`${this.apiUrl}/${gameId}`);
  }

  updateGameById(game: Game): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${game.id}`, game);
  }

  deleteGameById(gameId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${gameId}`);
  }

  postGame(game: Game): Observable<void> {
    return this.http.post<void>(this.apiUrl, game, httpOptions);
  }
}
