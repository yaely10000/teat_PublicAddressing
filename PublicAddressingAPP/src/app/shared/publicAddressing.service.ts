import { Injectable } from '@angular/core';
import { HttpClient } from "@angular/common/http";
import { environment } from '../../environments/environment';
import { PublicAddressing } from './publicAddressing.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PublicAddressingService {

  apiUrl: string = environment.apiBaseUrl + '/PublicAddressing'
  list: PublicAddressing[] = [];
  formSubmitted: boolean = false;
  constructor(private http: HttpClient) { }

  // שליפת כל הרשומות
  getAll() {
    this.http.get<PublicAddressing[]>(this.apiUrl).subscribe({
      next: res => {
        this.list = res as PublicAddressing[]
      },
      error: err => { console.log(err) }
    });
  }

  // שליפה לפי Id
  getById(id: number): Observable<PublicAddressing> {
    return this.http.get<PublicAddressing>(`${this.apiUrl}/${id}`);
  }

  // יצירה
  create(item: PublicAddressing): Observable<PublicAddressing> {
    item.unit = null;
    item.createDate = null;
    return this.http.post<PublicAddressing>(this.apiUrl, item);
  }

  // עדכון
  update(id: number, item: PublicAddressing): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, item);
  }

  // מחיקה
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

}
