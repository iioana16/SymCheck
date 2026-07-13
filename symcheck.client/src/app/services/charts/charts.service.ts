import { Injectable } from '@angular/core';
import { DiseasePredictionDTO } from 'src/app/models/disease.model';
import { ChartConfiguration } from 'chart.js';

@Injectable({
  providedIn: 'root'
})
export class ChartDataService {

  prepareBarChartData(predictions: DiseasePredictionDTO[]): ChartConfiguration<'bar'>['data'] {
    const labels = predictions.map(p => p.disease);
    const probabilities = predictions.map(p => p.confidence);

    return {
      labels,
      datasets: [{
        label: 'Confidence (%)',
        data: probabilities,
        backgroundColor: '#4e79a7'
      }]
    };
  }

  preparePieChartData(predictions: DiseasePredictionDTO[]): ChartConfiguration<'pie'>['data'] {
    const labels = predictions.map(p => p.disease);
    const matchedCounts = predictions.map(
      p => p.explanation?.matchedSymptoms?.length || 0
    );

    return {
      labels,
      datasets: [{
        label: 'Matched Symptoms',
        data: matchedCounts,
        backgroundColor: [
          '#e15759',
          '#76b7b2',
          '#af7aa1',
          '#59a14f',
          '#edc949'
        ]
      }]
    };
  }
}
