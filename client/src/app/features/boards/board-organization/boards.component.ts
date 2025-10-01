import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BoardsService, Board } from '../../../core/services/board.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../../../shared/components/header/header.component';

@Component({
  selector: 'app-boards',
  imports: [CommonModule, FormsModule, HeaderComponent],
  templateUrl: './boards.component.html',
  styleUrls: ['./boards.component.scss']
})
export class BoardsComponent implements OnInit {
  orgId!: string;
  boards: Board[] = [];
  newBoard: { title: string } | null = null;
  loading: boolean = false;
  successMessage = '';
  errorMessage = '';
  router = inject(Router);

  constructor(
    private route: ActivatedRoute,
    private boardsService: BoardsService
  ) {}

  private parseBackendError(err: any): string {
    if (err.error && err.error.errors) {
      const errors = err.error.errors;
      return Object.keys(errors)
        .map(field => `${field}: ${errors[field].join(', ')}`)
        .join(' | ');
    }
    return err.error?.title || 'Unexpected error';
  }

  ngOnInit() {
    this.orgId = this.route.snapshot.paramMap.get('orgId')!;
    this.loadBoards();
  }

  loadBoards() {
    this.boardsService.getBoardsByOrganization(this.orgId).subscribe({
      next: (res) => this.boards = res,
      error: (err) => console.error(err)
    });
  }

  addBoardDraft() {
    this.newBoard = { title: '' };
  }

  confirmBoard() {
    if (!this.newBoard?.title.trim()) return;

    const payload: Board = {
      name: this.newBoard.title,
      organizationId: this.orgId
    };

    this.loading = true;

    this.boardsService.createBoard(payload).subscribe({
      next: (board) => {
        this.boards.push(board);
        this.newBoard = null;
        this.successMessage = `Board created! ID: ${board.boardId}`;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error completo:', err);
        this.errorMessage = this.parseBackendError(err);
        this.loading = false;
      }
    });
  }

  cancelBoard() {
    this.newBoard = null;
  }

  enterBoard(boardId: string){
    this.router.navigate(['/org', this.orgId, 'board', boardId]);
  }
}
