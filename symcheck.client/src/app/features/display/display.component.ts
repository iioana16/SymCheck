import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { DiseasePredictionDTO, UrgencyDTO, FollowUpQuestionDTO, PredictionResponseDTO, DiseaseDetails } from 'src/app/models/disease.model';
import { SymptomService } from 'src/app/services/symptom/symptom.service';
import { ChartConfiguration } from 'chart.js';
import { ChartDataService } from 'src/app/services/charts/charts.service';
import { HistoryService } from 'src/app/services/history/history.service';
import { AuthService } from 'src/app/services/auth/auth.service';
import { HistoryEntry } from 'src/app/models/history.model';

interface DiseasePredictionWithUI extends DiseasePredictionDTO {
  description?: string;
  precautions?: string[];
  loadingDetails?: boolean;
}

@Component({
  selector: 'app-display',
  templateUrl: './display.component.html',
  styleUrls: ['./display.component.css']
})
export class DisplayComponent implements OnInit {
  selectedSymptoms: string[] = [];
  predictions: DiseasePredictionWithUI[] = [];
  isLoading = true;
  error = '';
  urgency: UrgencyDTO | null = null;
  followUpQuestions: FollowUpQuestionDTO[] = [];
  message: string | null = null;
  diseaseDetailsMap: { [key: string]: DiseaseDetails } = {};

  // Chart data & config
  barChartData!: ChartConfiguration<'bar'>['data'];
  pieChartData!: ChartConfiguration<'pie'>['data'];

  barChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    plugins: { legend: { display: false }, tooltip: { enabled: true } },
    scales: { y: { beginAtZero: true, max: 100 } }
  };

  pieChartOptions: ChartConfiguration<'pie'>['options'] = {
    responsive: true,
    plugins: { legend: { position: 'bottom' } }
  };

  barChartType: 'bar' = 'bar';
  pieChartType: 'pie' = 'pie';

  constructor(
    private router: Router,
    private symptomService: SymptomService,
    private chartDataService: ChartDataService,
    private historyService: HistoryService,
    private authService: AuthService
  ) {
    const nav = this.router.getCurrentNavigation();
    this.selectedSymptoms = nav?.extras?.state?.['selectedSymptoms'] || [];
  }

  ngOnInit(): void {

    if (this.selectedSymptoms.length === 0) {
      this.error = 'No symptoms selected.';
      this.isLoading = false;
      return;
    }

    this.symptomService.getAllDiseaseDetails().subscribe({
      next: (details) => {

        details.forEach(d => {
          this.diseaseDetailsMap[d.disease.toLowerCase()] = d;
        });

        this.loadPredictions();
      },
      error: () => {
        this.error = 'Failed to load disease details.';
        this.isLoading = false;
      }
    });
  }

  loadDetails(prediction: DiseasePredictionWithUI) {
    if (prediction.description) return;

    prediction.loadingDetails = true;

    this.symptomService.getDiseaseInfo(prediction.disease).subscribe({
      next: (info) => {
        prediction.description = info.description;
        prediction.precautions = info.precautions;
        prediction.loadingDetails = false;
      },
      error: () => {
        prediction.loadingDetails = false;
      }
    });
  }

  updateCharts(predictions: DiseasePredictionDTO[]) {
    this.barChartData = this.chartDataService.prepareBarChartData(predictions);
    this.pieChartData = this.chartDataService.preparePieChartData(predictions);
  }

  private saveToHistory() {
    const userId = this.authService.getUserId();
    if (!userId) {
      console.warn('User not logged in - skipping history save.');
      return;
    }

    const historyEntry: HistoryEntry = {
      symptoms: this.selectedSymptoms,
      predictions: this.predictions,
      timestamp: new Date() 
    };

    this.historyService.addToHistory(userId, historyEntry).subscribe({
      next: () => console.log('History saved.'),
      error: (err) => console.error('Failed to save history:', err)
    });
  }

  private loadPredictions(): void {

    this.symptomService.predictDisease(this.selectedSymptoms).subscribe({

      next: (result: PredictionResponseDTO) => {

        this.predictions = result.predictions.map(p => {

          const details = this.diseaseDetailsMap[p.disease.toLowerCase()];

          return {
            ...p,
            description: details?.description,
            precautions: details?.precautions ?? []
          };
        });

        this.urgency = result.urgency;
        this.followUpQuestions = result.followUpQuestions;
        this.message = result.message ?? null;

        this.updateCharts(this.predictions);
        this.saveToHistory();

        this.isLoading = false;
      },

      error: () => {
        this.error = 'Failed to fetch predictions.';
        this.isLoading = false;
      }
    });
  }

}
