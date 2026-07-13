import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ConsultationService } from 'src/app/services/consultation/consultation.service';
import { AuthService } from 'src/app/services/auth/auth.service';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {

  userId: string = '';

  consultations: any[] = [];
  lastConsultation: any = null;

  totalConsultations = 0;

  topSymptoms: Array<{ name: string; count: number }> = [];

  symptomChartLabels: string[] = [];

  symptomChartData = [
    {
      data: [] as number[],
      label: 'Most experienced symptoms'
    }
  ];

  urgencyChartLabels: string[] = [
    'Low',
    'Medium',
    'High'
  ];

  urgencyChartData = [
    {
      data: [0, 0, 0]
    }
  ];

  constructor(
    private consultationService: ConsultationService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {

    this.userId = this.authService.getUserId() || '';

    this.loadConsultations();
  }

  loadConsultations() {

    this.consultationService
      .list(this.userId)
      .subscribe((res: any[]) => {

        this.consultations = (res || []).sort((a, b) =>
          new Date(b.lastUpdated || b.LastUpdated).getTime() -
          new Date(a.lastUpdated || a.LastUpdated).getTime()
        );

        this.totalConsultations = this.consultations.length;

        this.lastConsultation =
          this.consultations.length
            ? this.consultations[0]
            : null;

        this.generateStatistics();
      });
  }

  continueConsultation() {

    if (!this.lastConsultation) {
      this.router.navigate(['/consultation']);
      return;
    }

    this.router.navigate(['/consultation']);
  }

  generateStatistics() {

    const symptomCounter: Record<string, number> = {};

    let low = 0;
    let medium = 0;
    let high = 0;

    for (const consultation of this.consultations || []) {

      const steps = consultation?.steps || [];

      for (const step of steps) {

        // ======================
        // SYMPTOMS (REAL DATA)
        // ======================
        const symptoms = step?.symptoms || [];

        for (const s of symptoms) {

          let name = '';

          if (typeof s === 'string') {
            name = s;
          } else if (s?.name) {
            name = s.name;
          }

          name = name?.trim()?.toLowerCase();

          if (!name) continue;

          symptomCounter[name] = (symptomCounter[name] || 0) + 1;
        }

        // ======================
        // URGENCY (REAL DATA)
        // ======================
        const levelRaw =
          step?.urgency?.level ??
          step?.urgencyLevel ??
          '';

        const level = levelRaw?.toString()?.trim()?.toLowerCase();

        switch (level) {
          case 'low':
            low++;
            break;

          case 'medium':
            medium++;
            break;

          case 'high':
          case 'severe':
            high++;
            break;
        }
      }
    }

    // ======================
    // TOP SYMPTOMS (REAL)
    // ======================
    const sorted = Object.entries(symptomCounter)
      .sort((a, b) => b[1] - a[1])
      .slice(0, 7);

    this.topSymptoms = sorted.map(([name, count]) => ({
      name,
      count
    }));

    this.symptomChartLabels = sorted.map(x => x[0]);

    this.symptomChartData = [
      {
        data: sorted.map(x => x[1]),
        label: 'Most experienced symptoms'
      }
    ];

    // ======================
    // URGENCY CHART
    // ======================
    this.urgencyChartData = [
      {
        data: [low, medium, high]
      }
    ];
  }

}