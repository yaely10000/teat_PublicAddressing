import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { UnitReport } from '../shared/unitReport.model';
import { UnitService } from '../shared/unit.service';
import { combineLatest } from 'rxjs';

@Component({
  selector: 'app-report',
  standalone: true,
  imports: [CommonModule,  MatTableModule, MatCardModule, MatProgressSpinnerModule],
  templateUrl: './report.html',
  styleUrls: ['./report.scss']
})
export class ReportComponent implements OnInit {
  dataSource = new MatTableDataSource<UnitReport>([]);
  displayedColumns: string[] = [
    'unitTitle',
    'currentMonthCount',
    'previousMonthCount',
    'sameMonthLastYearCount'
  ];
  loading = true;


  constructor(private unitService: UnitService) { }

  ngOnInit(): void {
    combineLatest([
      this.unitService.getAll(),
      this.unitService.getUnitReport()
    ])
      .subscribe({
        next: ([unitLST, reportLST]) => {
          this.dataSource.data =
            reportLST.map(report => {
              var u = unitLST.find(u => Number(u.unitID) === Number(report.unitID));
              if (u) { report.unitTitle = u.title; }
              return report;
            });
          this.loading = false;
        },
        error: (err) => {
          console.error('שגיאה בטעינת הדוח', err);
          this.loading = false;
        }
      });
  }


}
