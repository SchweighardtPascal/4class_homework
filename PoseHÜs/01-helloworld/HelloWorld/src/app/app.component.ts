import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CounterComponent } from './counter/counter.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CounterComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  protected readonly title = signal('HelloWorld');

  private _counter: number = 0;

  public get counter(): number {
    return this._counter;
  }

  increment(): void {
    this._counter++;
  }

  decrement(): void {
    this._counter--;
  }

}
