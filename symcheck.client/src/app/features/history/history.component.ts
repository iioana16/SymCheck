import { Component, OnInit } from '@angular/core';
import { HistoryService } from 'src/app/services/history/history.service';
import { AuthService } from 'src/app/services/auth/auth.service';
import { HistoryEntry } from 'src/app/models/history.model';
import { DiseasePredictionDTO } from 'src/app/models/disease.model';
import { Router } from '@angular/router';
import { SymptomService } from 'src/app/services/symptom/symptom.service';

interface DiseasePredictionWithUI extends DiseasePredictionDTO {
  showDetails: boolean;
  description?: string;
  precautions?: string[];
}

interface HistoryEntryWithUI extends HistoryEntry {
  predictions: DiseasePredictionWithUI[];
}

@Component({
  selector: 'app-history',
  templateUrl: './history.component.html',
  styleUrls: ['./history.component.css']
})
export class HistoryComponent implements OnInit {
  history: HistoryEntryWithUI[] = [];
  isLoading = true;
  error = '';

  searchTerm: string = '';
  sortAscending: boolean = false; 
  filteredHistory: HistoryEntryWithUI[] = [];

  constructor(
    private historyService: HistoryService,
    private authService: AuthService,
    private symptomService: SymptomService
  ) {}

  ngOnInit(): void {
    const userId = this.authService.getUserId();
    if (!userId) {
      this.error = 'User not logged in.';
      this.isLoading = false;
      return;
    }

    this.historyService.getHistory(userId).subscribe({
      next: (entries) => {
        this.history = entries.map((entry, index) => ({
          ...entry,
          originalIndex: index,
          predictions: entry.predictions.map((p: any) => ({
            ...p,
            showDetails: false,
            description: null,
            precautions: []
          }))
        }));
        this.filterAndSort();
        this.isLoading = false;
      },
      error: () => {
        this.error = 'Failed to load history.';
        this.isLoading = false;
      }
    });
  }

  formatDate(date: any): string {
    return new Date(date).toLocaleString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  toggleDetails(prediction: DiseasePredictionWithUI): void {
    prediction.showDetails = !prediction.showDetails;

    if (prediction.showDetails && !prediction.description) {
      this.symptomService.getDiseaseInfo(prediction.disease).subscribe({
        next: (info) => {
          prediction.description = info.description || 'No description available';
          prediction.precautions = info.precautions || [];
        },
        error: () => {
          prediction.description = 'Failed to load details';
          prediction.precautions = [];
        }
      });
    }
  }

  filterAndSort(): void {
    console.log('Search term:', this.searchTerm);
    this.filteredHistory = this.history.filter(entry =>
      entry.predictions.some(prediction =>
        prediction.disease.toLowerCase().includes(this.searchTerm.toLowerCase())
      )
    ).sort((a, b) => {
      const dateA = a.timestamp ? new Date(a.timestamp).getTime() : 0;
      const dateB = b.timestamp ? new Date(b.timestamp).getTime() : 0;
      return this.sortAscending ? dateA - dateB : dateB - dateA;
    });
  }
  
  toggleSortOrder(): void {
    this.sortAscending = !this.sortAscending;
    this.filterAndSort();
  }

  openEntryPdf(entry: any): void {
    const userId = this.authService.getUserId();
    if (!userId) {
      alert('User not logged in.');
      return;
    }

    if (entry.originalIndex === undefined) {
      alert('Index missing for this entry.');
      return;
    }

    this.historyService.getHistoryEntryPdf(userId, entry.originalIndex).subscribe({
      next: (pdfBlob) => {
        const url = window.URL.createObjectURL(pdfBlob);
        window.open(url, '_blank'); 
      },
      error: () => alert('Failed to open PDF.')
    });
  }


  // `SymCheck_History_${entryIndex}.pdf`
}