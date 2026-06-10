[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/9aEaMZTn)
# Angular Intro: GameSuite

## Routing

- app.component: Main page
- `ng g c game-name --skip-tests` for
  - tic-tac-toe
  - connect-four
  - pacman
  - ping-pong
  - tetris
- clear app.component and use component-selectors
- add routes:
  ```
  const routes: Routes = [
    { path: '', redirectTo: '/tic-tac-toe', pathMatch: 'full' },
    { path: 'tic-tac-toe', component: TicTacToeComponent },
    { path: 'tetris', component: TetrisComponent }
  ];
  ```
- add router link navigation bar
  ```
  <ul>
    <li><a routerLink="/tic-tac-toe">Tic-Tac-Toe</a></li>
    <li><a routerLink="/tetris">Tetris</a></li>
  </ul>
  ```

## CSS Styling

- styles.css
  ```
  body {
    max-width: 720px;
    margin: 0 auto;
    font-family: 'Gill Sans', 'Gill Sans MT', Calibri, 'Trebuchet MS', sans-serif;
  }
  ```

- app.component css: Style `ul` and `li`
  - no list item icons
  - blue background
  - white foreground
    ```
    ul {
      list-style-type: none;
      margin: 0;
      padding: 10px;
      overflow: hidden;
      background-color: blue;
      color: white;
    }
    ```
  - li floating left

    ```
    ul li {
      float: left;
      margin-right: 10px;
    }
    ```
  - a color white
    ```
    ul li a {
      color: white;
    }
    ```

## Styling tic-tac-toe board

- hard-coded table rows and cols
- width/height vars
- border-collapse

### Table styling
```
table.tictactoe-board {
  border-collapse: collapse;
}

table.tictactoe-board td {
  --width: 75px;
  border: 1px solid black;
  width: var(--width);
  height: var(--width);
}

td {
  text-align: center;
  vertical-align: middle;
  font-size: 50px;
  color: white;
}
```

### Styles for X/O
```
.occupied-X {
  background-color: red;
}

.occupied-O {
  background-color: blue;
}
```

## Table structure

### Code behind model

```
  boardContent = [
      [0, 0, 0],
      [0, 0, 0],
      [0, 0, 0],
    ];
```

### Layout
```
<table class="tictactoe-board">
  <tbody>
    <tr *ngFor="let row of board.boardContent; let rowIx = index">
      <td *ngFor="let col of row; let colIx = index" [class]="col | playerName | playerClass"
        (click)="board.set(colIx, rowIx)">
        {{col | playerName}}
      </td>
    </tr>
  </tbody>
</table>
```
### Set css class dynamically with [class] property binding 

- use `class` binding
  ```
  [class]="getStyle(colIx, rowIx)"
  ```

- return css class in `.ts`

  ```
  getStyle(col: number, row: number): string {
    const playerNames = ['', 'X', 'O'];
    return `occupied-${playerNames[this.board.boardContent[row][col]]}`;
  }
  ```


### Set css class dynamically with pipes

- `ng generate pipe tic-tac-toe`
- Player into name pipe:

  ```
      @Pipe({
      name: 'playerName'
    })
    export class PlayerIntoNamePipe implements PipeTransform {
      /** Array with player names. */
      private playerNames = ['', 'X', 'O'];

      transform(player: number, ...args: unknown[]): string {
        if (player < 0 || player > 2) {
          throw new Error('Invalid player');
        }

        return this.playerNames[player];
      }
    }
    ```

  - Name into css class pipe:

    ```
    @Pipe({
      name: 'playerClass'
    })
    export class PlayerNameIntoToClassPipe implements PipeTransform {
      transform(player: string, ...args: unknown[]): string {
        return `occupied-${player}`;
      }
    }
    ```

## Model-View-Controller (MVC) - ??

- **View** is obviously the `html` and `css` part of a component
- **Controller** perhaps the `ts` part
- Is a component `ts` part a good place for the **model**?
  - Testability
  - Reusability
  - Constraints from the Angular component life cycle (game state is lost during routing)


### Create class `tic-tac-toe-board`

- create a `model` folder at the `src` level
- `ng g cl tic-tac-toe` (`ng generate class <class-name>`)
- We develop the model isolated, view-independent, and test-driven
  - use a `number[][]` instead of a `string[][]` for the board 
  - create the text display and css class with `pipes` (see above)

### TDD!
- Run karma tests: `ng test`
- test first! => TDD
  - create board content, currentPlayer, winner, restart
  - set a cell in the board for currentPlayer and switch player
  - checkWinner for rows, cols, diagonals

## Component Lifecycle

### `OnInit`, `OnDestroy`

- A component dies and is recreated with routing, watch it:
  ```
  export class TicTacToeComponent implements OnInit, OnDestroy {
    ngOnDestroy(): void {
      console.log('TicTacToeComponent destroyed');
    }
    ngOnInit(): void {
      console.log('TicTacToeComponent initialized');
    }
  }
  ```

### Services

- Collect service and utility classes in a common `services` folder in `src`, next to `app`
- `ng generate service data` or short `ng g s data` creates

  ```
  import { Injectable } from '@angular/core';

  @Injectable({
    providedIn: 'root'
  })
  export class DataService {

    constructor() { }
  }
  ```
- The default is that with `providedIn: 'root'`, a singleton instance is available for all modules part of the app.
### Dependency Injection

- Watch https://www.youtube.com/watch?v=J1f5b4vcxCQ
- Whenever a component requires access to a service, it simply requests it via constructor dependency injection:

  ```
  export class TicTacToeComponent implements OnInit, OnDestroy {
    board: TicTacToeBoard;

    constructor(private dataService: DataService) {
      this.board = this.dataService.board;
    }
  ```
- Now, the TicTacComponent always gets a reference to the global singleton game state via the data service at initialization.



