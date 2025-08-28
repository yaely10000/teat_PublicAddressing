import { Component, ElementRef, ViewChild, OnInit, signal } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CommonModule } from '@angular/common';
import { UnitService } from '../shared/unit.service';
import { PublicAddressingService } from '../shared/publicAddressing.service';
import { Unit } from '../shared/unit.model';


@Component({
  selector: 'app-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    HttpClientModule,
    MatSnackBarModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCardModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './form.html',
  styleUrl: './form.scss'
})
export class FormComponent implements OnInit {
  @ViewChild('firstInput') firstInput!: ElementRef;
  form: FormGroup;
  units: Unit[] = [];
  loading = signal(false);

  constructor(
    private unitService: UnitService,
    private publicAddressingService: PublicAddressingService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar) {
    this.form = this.fb.group({
      addresserName: ['', [Validators.required, Validators.maxLength(100)]],
      addresserPhone: ['', [Validators.required, Validators.maxLength(10)]],
      addresserEmail: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
      unitId: [null, Validators.required],
      description: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.unitService.getAll().subscribe((unitsLst) => {
      this.units = unitsLst;
    });
    // Autofocus על השדה הראשון
    setTimeout(() => this.firstInput?.nativeElement.focus(), 0);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);

    this.publicAddressingService.create(this.form.value).subscribe({
      next: () => {
        this.loading.set(false);
        this.snackBar.open('טופס נשלח בהצלחה!', 'סגור', { duration: 3000 });
        this.form.reset();
        localStorage.removeItem('publicAddressingForm');
        setTimeout(() => this.firstInput?.nativeElement.focus(), 0);
      },
      error: (err) => {
        this.loading.set(false);
        console.error(err);
        this.snackBar.open('אירעה שגיאה בשליחת הטופס.', 'סגור', { duration: 3000 });
      }
    });
  }
}

