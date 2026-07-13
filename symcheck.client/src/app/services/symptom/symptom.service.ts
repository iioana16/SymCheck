import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/app/environment/environment';
import { DiseaseInfo,  DiseasePredictionDTO,  DiseaseSymptom, DiseaseDetails, PredictionResponseDTO} from 'src/app/models/disease.model';

@Injectable({
  providedIn: 'root'
})
export class SymptomService {
  private apiBase = environment.apiBaseUrl + '/api/disease';
  private predictEndpoint = environment.apiBaseUrl + '/api/prediction/predict';

  constructor(private http: HttpClient) {}

  getAllDisease(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiBase}/diseases`);
  }

  getAllSymptoms(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiBase}/symptoms`);
  }

  getDiseaseInfo(diseaseName: string): Observable<DiseaseInfo> {
    return this.http.get<DiseaseInfo>(`${this.apiBase}/${diseaseName}`);
  }

  getDiseaseDetails(diseaseName: string): Observable<DiseaseDetails> {
    return this.http.get<DiseaseDetails>(`${this.apiBase}/details/${diseaseName}`);
  }

  getAllDiseaseDetails(): Observable<DiseaseDetails[]> {
    return this.http.get<DiseaseDetails[]>(`${this.apiBase}/details`);
  }
  

  predictDisease(symptoms: string[]): Observable<PredictionResponseDTO> {
    return this.http.post<PredictionResponseDTO>(
      this.predictEndpoint,
      {
        symptoms: symptoms.map(s => ({
          name: s,
          severity: 1
        }))
      }
    );
  }

  predictConsultation(symptoms: { name: string; severity: number }[]) {
    return this.http.post<PredictionResponseDTO>(
      this.predictEndpoint,
      {
        symptoms: symptoms
      }
    );
  }
}
