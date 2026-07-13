import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/app/environment/environment';
import { HistoryEntry } from 'src/app/models/history.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class HistoryService {
  private apiBase = environment.apiBaseUrl + '/api/history'; 

  constructor(private http: HttpClient) {}

  addToHistory(userId: string, entry: HistoryEntry): Observable<any> {
    return this.http.post(`${this.apiBase}/${userId}`, entry);
  }

  getHistory(userId: string): Observable<HistoryEntry[]> {
    return this.http.get<HistoryEntry[]>(`${this.apiBase}/${userId}`);
  }

  getHistoryEntryPdf(userId: string, entryIndex: number): Observable<Blob> {
    return this.http.get(`${this.apiBase}/${userId}/pdf/${entryIndex}`, { responseType: 'blob' });
  }

}
