import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'color',
  standalone: true
})
export class PlayerIntoColor implements PipeTransform {
  private colors = ['white', 'red', 'blue'];

  transform(player: number, ...args: unknown[]): string {
    if (player < 0 || player > 2) {
      throw new Error('Invalid player');
    }

    return this.colors[player];
  }
}
