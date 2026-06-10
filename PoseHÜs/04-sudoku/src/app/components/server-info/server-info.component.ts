import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

import { ServerInfoDto } from '../../models/server-info-dto';
import { SudokuService } from '../../services/sudoku.service';

@Component({
  selector: 'app-server-info',
  templateUrl: './server-info.component.html',
  styleUrls: ['./server-info.component.css'],
  imports: [CommonModule]
})
export class ServerInfoComponent implements OnInit {
  serverInfo: ServerInfoDto = {};
  
  constructor(private router: Router,private sudokuService: SudokuService) {}

  ngOnInit(): void {
  
    this.sudokuService.getServerInfo().subscribe({
      next: data=>{
        this.serverInfo = data;
      },
      error: error=>{
        console.error('Error loading server info:', error);
      }
    });
   }


}
