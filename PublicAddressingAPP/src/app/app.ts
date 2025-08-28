import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FormComponent } from './form/form';
import { ReportComponent } from './report/report';
import { NavbarComponent } from './nav';

@Component({
  selector: 'app-root',
    imports: [RouterOutlet,CommonModule, NavbarComponent, FormComponent, ReportComponent],

  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('PublicAddressingAPP');
}
