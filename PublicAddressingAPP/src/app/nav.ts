import { Component, signal } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'app-navbar',
    standalone: true,
    imports: [CommonModule, MatToolbarModule, MatButtonModule],
    template: `
    <mat-toolbar color="primary" class="navbar">
      <span class="logo">מערכת פניות ציבור</span>
      <span class="spacer"></span>
      <button mat-button
              [class.active]="currentView() === 'form'"
              (click)="currentView.set('form')">
        טופס
      </button>
      <button mat-button
              [class.active]="currentView() === 'report'"
              (click)="currentView.set('report')">
        דוח
      </button></mat-toolbar>
  `,
    styles: [`
    .navbar { display: flex; flex-wrap: wrap; align-items: center; }
    .spacer { flex: 1 1 auto; }
    .active {
      border-bottom: 2px solid yellow; /* קו תחתון בולט */
      font-weight: bold;
    }

    @media (max-width: 600px) {
      .navbar { flex-direction: column; align-items: start; }
      button { width: 100%; text-align: left; }
      .active { border-bottom: none; background-color: rgba(255,255,255,0.2); }
    }
  `]
})
export class NavbarComponent {
    currentView = signal<'form' | 'report'>('form');
}
