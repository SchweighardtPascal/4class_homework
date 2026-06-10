import { Component } from '@angular/core';

@Component({
  selector: 'app-counter',
  imports: [],
  templateUrl: './counter.component.html',
  styleUrl: './counter.component.scss'
})
export class CounterComponent {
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
