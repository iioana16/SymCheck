import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/app/environment/environment';
import { SymptomInput } from 'src/app/models/disease.model';

@Injectable({
  providedIn: 'root'
})
export class ConsultationService {

  private baseUrl = environment.apiBaseUrl + '/api/Consultations';

  constructor(private http: HttpClient) {}

  create(userId: string, symptoms: SymptomInput[]): Observable<any> {
    return this.http.post(
      `${this.baseUrl}/${userId}`,
      { symptoms }
    );
  }

  update(userId: string, consultationId: string, symptoms: SymptomInput[]): Observable<any> {
    return this.http.post(
      `${this.baseUrl}/${userId}/${consultationId}`,
      { symptoms }
    );
  }

  get(userId: string, consultationId: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${userId}/${consultationId}`);
  }

  list(userId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/${userId}`);
  }

  delete(userId: string, consultationId: string) {
    return this.http.delete(`${this.baseUrl}/${userId}/${consultationId}`);
  }
}