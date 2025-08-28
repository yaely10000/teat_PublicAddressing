import { Unit } from './unit.model';
import { Injectable, OnDestroy } from '@angular/core';
import { HttpClient } from "@angular/common/http";
import { environment } from '../../environments/environment';
import { Observable, of,  tap } from 'rxjs';
import { UnitReport } from './unitReport.model';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Injectable({
  providedIn: 'root'
})
export class UnitService {

  apiUrl: string = environment.apiBaseUrl + '/Unit'
  list: Unit[] = [];

  constructor(private http: HttpClient) { }


  // שליפת כל הרשומות
  getAll(): Observable<Unit[]> {
    if (this.list.length === 0) {
      return this.http.get<Unit[]>(`${this.apiUrl}/GetAll`)
        .pipe(
          // takeUntilDestroyed(),
          tap(res => {
            this.list = res as Unit[];
          })
        );
    }
    return of(this.list);
  }


  getUnitReport(): Observable<UnitReport[]> {
    return this.http.get<UnitReport[]>(`${this.apiUrl}/GetUnitReport`);
  }

}
