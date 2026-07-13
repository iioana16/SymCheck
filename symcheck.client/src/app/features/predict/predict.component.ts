import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { HistoryService } from 'src/app/services/history/history.service';
import { SymptomService } from 'src/app/services/symptom/symptom.service';

@Component({
  selector: 'app-predict',
  templateUrl: './predict.component.html',
  styleUrls: ['./predict.component.css']
})
export class PredictComponent implements OnInit {
  allSymptoms: string[] = [];
  filteredSymptoms: string[] = [];
  selectedSymptoms: string[] = [];
  searchQuery: string = '';
  showAll: boolean = false;

  constructor(
    private symptomService: SymptomService, 
    private router: Router,
    private historyService: HistoryService
  ) {}

  ngOnInit(): void {
    this.symptomService.getAllSymptoms().subscribe({
      next: (symptoms) => {
        this.allSymptoms = symptoms;
        this.filteredSymptoms = [];
      },
      error: (err) => {
        console.error('Error loading symptoms', err);
      }
    });
  }

  onSearchChange(): void {
    const query = this.searchQuery.toLowerCase().trim();

    if (!query) {
      if (this.showAll) {
        this.filteredSymptoms = this.allSymptoms.filter(symptom => !this.selectedSymptoms.includes(symptom));
      } else {
        this.filteredSymptoms = [];
      }
      return;
    }

    this.filteredSymptoms = this.allSymptoms.filter(symptom =>
      symptom.toLowerCase().includes(query) &&
      !this.selectedSymptoms.includes(symptom)
    );
  }

  toggleShowAll(): void {
    this.showAll = !this.showAll;

    if (this.showAll) {
      if (!this.searchQuery) {
        this.filteredSymptoms = this.allSymptoms.filter(symptom => !this.selectedSymptoms.includes(symptom));
      }
    } else {
      this.filteredSymptoms = [];
    }
  }

  selectSymptom(symptom: string): void {
    if (!this.selectedSymptoms.includes(symptom)) {
      this.selectedSymptoms.push(symptom);
    }
  }

  onClear() {
    this.searchQuery = '';
    this.filteredSymptoms = [];
  }

  removeSymptom(symptom: string): void {
    this.selectedSymptoms = this.selectedSymptoms.filter(s => s !== symptom);
    this.onSearchChange();
  }

  goToResultPage() {
    if (this.selectedSymptoms.length < 3) {
      return;
    }

    this.router.navigate(['/display'], {
      state: {
        selectedSymptoms: [...this.selectedSymptoms],
      }
    });
  }
 
}