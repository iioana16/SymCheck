import { Component, OnInit } from '@angular/core';
import { SymptomService } from 'src/app/services/symptom/symptom.service';
import { DiseaseDetails } from 'src/app/models/disease.model';

@Component({
  selector: 'app-disease-info',
  templateUrl: './disease-info.component.html',
  styleUrls: ['./disease-info.component.css'],
})
export class DiseaseInfoComponent implements OnInit {

  diseases: DiseaseDetails[] = [];
  filteredDiseases: DiseaseDetails[] = [];

  searchQuery: string = '';

  loading: boolean = true;

  constructor(
    private symptomService: SymptomService
  ) {}

  ngOnInit(): void {
    this.loadDiseases();
  }

  loadDiseases(): void {

    this.loading = true;

    this.symptomService.getAllDiseaseDetails()
      .subscribe({

        next: (data) => {

          this.diseases = data;

          this.filteredDiseases = data;

          this.loading = false;
        },

        error: (err) => {

          console.error('Error loading diseases', err);

          this.loading = false;
        }

      });
  }

  filterDiseases(): void {

    const query = this.searchQuery
      .toLowerCase()
      .trim();

    if (!query) {

      this.filteredDiseases = this.diseases;
      return;
    }

    this.filteredDiseases = this.diseases.filter(d =>
      d.disease.toLowerCase().includes(query)
    );
  }
}