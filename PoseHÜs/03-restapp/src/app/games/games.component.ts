import { CommonModule } from '@angular/common';
import { Component, effect, inject, OnInit, signal } from '@angular/core';
import { Game } from '../../models/game.model';
import { DataService } from '../../services/data.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-games',
  templateUrl: './games.component.html',
  styleUrls: ['./games.component.css'],
  imports: [CommonModule],
})
export class GamesComponent implements OnInit {
  private readonly gameService = inject(DataService);
  readonly router = inject(Router);

  public games = signal<Game[]>([]);

  ngOnInit(): void {
    this.loadGames();
  }

  private loadGames(): void {
    this.gameService.getGames().subscribe((games) => {
      this.games.set(games.filter((game) => game.name !== null && game.name !== ''));
    });
  }

  public delete(game: Game): void {
    this.gameService.deleteGameById(game.id).subscribe({
      next: () => {
        alert(`Successfully deleted game ${game.name}`);
      },
      error: () => alert(`Failed to delete game ${game.name}`)
    });

    this.loadGames();
  }
}

