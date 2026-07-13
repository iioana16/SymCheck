import { Component, OnInit } from '@angular/core';
import { ConsultationService } from 'src/app/services/consultation/consultation.service';
import { AuthService } from 'src/app/services/auth/auth.service';
import { SymptomService } from 'src/app/services/symptom/symptom.service';
import { DiseaseDetails } from 'src/app/models/disease.model';
import { timer } from 'rxjs';
import { of, forkJoin } from 'rxjs';
import { map, tap, catchError } from 'rxjs/operators';

@Component({
  selector: 'app-consultation',
  templateUrl: './consultation.component.html',
  styleUrls: ['./consultation.component.css']
})
export class ConsultationComponent implements OnInit {

  userId: string = '';

  consultations: any[] = [];
  selectedConsultation: any = null;
  consultationId: string | null = null;

  messages: any[] = [];

  symptoms: Array<{ name: string; severity: number }> = [];

  allSymptoms: string[] = [];
  filteredSymptoms: string[] = [];
  searchQuery: string = '';
  showAll: boolean = false;

  diseaseCache: Record<string, DiseaseDetails> = {};

  constructor(
    private service: ConsultationService,
    private authService: AuthService,
    private symptomService: SymptomService
  ) {}

  ngOnInit(): void {
    this.userId = this.authService.getUserId() || '';
    this.loadConsultations();

    this.symptomService.getAllSymptoms().subscribe(res => {
      this.allSymptoms = res || [];
    });
  }

  // ====================== CHAT ======================

  newChat() {
    this.selectedConsultation = null;
    this.consultationId = null;
    this.messages = [];
    this.symptoms = [];
  }

  toggleDiseaseDetails(p: any) {
    p.showDetails = !p.showDetails;
  }

  selectConsultation(c: any) {

    this.selectedConsultation = c;
    this.consultationId = c.id;
    this.messages = [];

    if (!c.steps?.length) return;

    const steps = c.steps;

    steps.forEach((step: any) => {

      const userText = step.symptoms?.map((s: any) =>
        typeof s === 'string' ? s : s.name
      ).join(', ') || '';

      // USER MESSAGE (sync)
      this.messages.push({
        type: 'user',
        symptoms: step.symptoms || [],
        text: userText,
        timestamp: step.createdAt || c.lastUpdated
      });

      // BOT MESSAGE
      const preds = step.predictions || [];

      this.enhancePredictions(preds).subscribe((enriched: any) => {

        this.messages.push({
          type: 'bot',
          predictions: enriched,
          urgency: step.urgency ?? null,
          message: step.message ?? null,
          followUpQuestion: step.followUpQuestion ?? null,
          symptoms: step.symptoms || [],
          timestamp: step.createdAt || c.lastUpdated
        });

        this.messages.sort((a, b) =>
          new Date(a.timestamp).getTime() - new Date(b.timestamp).getTime()
        );

      });
    });

    // restore input
    const lastStep = steps[steps.length - 1];

    this.symptoms = lastStep?.symptoms
      ? lastStep.symptoms.map((s: any) => ({
          name: typeof s === 'string' ? s : s.name,
          severity: typeof s === 'string' ? 2 : (s.severity || 2)
        }))
      : [];
  }


  // ====================== SYMPTOMS ======================

  selectSymptom(symptomName: string) {

    if (!this.symptoms.find(s => s.name === symptomName)) {
      this.symptoms.push({ name: symptomName, severity: 1 });
    }

    this.searchQuery = '';

    if (this.showAll) {

      this.filteredSymptoms = this.allSymptoms.filter(
        symptom =>
          !this.symptoms.some(
            s => s.name.toLowerCase() === symptom.toLowerCase()
          )
      );

    } else {
      this.filteredSymptoms = [];
    }
  }

  removeSymptom(symptomName: string) {
    this.symptoms = this.symptoms.filter(s => s.name !== symptomName);
  }

  changeSeverity(symptomName: string, newSeverity: number) {
    const symptom = this.symptoms.find(s => s.name === symptomName);
    if (symptom) symptom.severity = newSeverity;
  }

  getSeverityColor(severity: number): string {
    if (severity === 1) return 'light';
    if (severity === 2) return 'primary';
    return 'dark';
  }

  // ====================== SEND ======================

  sendMessage() {
    if (!this.symptoms.length) return;

    const payload = this.symptoms.map(s => ({
      name: s.name,
      severity: s.severity || 2
    }));

    const symptomsText = this.symptoms
      .map(s => `${s.name}${s.severity > 1 ? ' (' + s.severity + ')' : ''}`)
      .join(', ');

    this.messages.push({
      type: 'user',
      symptoms: payload,
      text: symptomsText,
      timestamp: new Date()
    });

    const request$ = !this.consultationId
      ? this.service.create(this.userId, payload)
      : this.service.update(this.userId, this.consultationId!, payload);

    request$.subscribe((res: any) => {

      const lastStep = res.steps?.[res.steps.length - 1];

      this.enhancePredictions(lastStep?.predictions || [])
        .subscribe((enriched: any) => {

          this.messages.push({
            type: 'bot',
            predictions: enriched,
            urgency: res?.urgency,
            message: res?.message,
            followUpQuestion: res?.followUpQuestions?.[0],
            symptoms: this.symptoms,
            timestamp: new Date()
          });

          this.maybeTriggerFollowUp(enriched);

          this.consultationId = res.id;
          this.selectedConsultation = res;

          this.loadConsultations();
        });
    });
  }

  // ====================== DISEASE DETAILS ======================

  getDiseaseDetailsSmart(diseaseName: string) {
    const key = diseaseName.toLowerCase().trim();

    if (this.diseaseCache[key]) {
      return of(this.diseaseCache[key]);
    }

    return this.symptomService.getDiseaseDetails(diseaseName).pipe(
      tap(details => {
        if (details) this.diseaseCache[key] = details;
      }),
      catchError(() => of(null))
    );
  }

  enhancePredictions(preds: any[]) {
    if (!preds?.length) return of([]);

    const requests = preds.map(p =>
      this.getDiseaseDetailsSmart(p.disease)
    );

    return forkJoin(requests).pipe(
      map((detailsList: any[]) => {

        return preds.map((p, i) => {
          const details = detailsList[i];

          return {
            ...p,
            showDetails: false,
            description: p.description ?? details?.description ?? null,
            precautions: p.precautions?.length ? p.precautions : (details?.precautions ?? []),
            symptoms: p.symptoms?.length ? p.symptoms : (details?.symptoms ?? [])
          };
        });

      })
    );
  }

  // ====================== LOAD ======================

  loadConsultations() {
    this.service.list(this.userId).subscribe(res => {
      this.consultations = (res || []).sort((a: any, b: any) =>
        new Date(b.lastUpdated || b.LastUpdated).getTime() -
        new Date(a.lastUpdated || a.LastUpdated).getTime()
      );
    });
  }

  deleteConversation(c: any, event: Event) {
    this.service.delete(this.userId, c.id).subscribe(() => {
      if (this.selectedConsultation?.id === c.id) {
        this.newChat();
      }
      this.loadConsultations();
    });
  }

  // ====================== UI HELPERS ======================

  formatMessageDateTime(date: any): string {
    if (!date) return '';

    const d = new Date(date);
    const today = new Date();
    const yesterday = new Date();
    yesterday.setDate(today.getDate() - 1);

    const time = d.toLocaleTimeString('en-GB', {
      hour: '2-digit',
      minute: '2-digit'
    });

    if (d.toDateString() === today.toDateString()) return `Today, ${time}`;
    if (d.toDateString() === yesterday.toDateString()) return `Yesterday, ${time}`;

    return d.toLocaleString('en-GB', {
      day: '2-digit',
      month: 'short',
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  onSearchChange() {
    const query = this.searchQuery.toLowerCase().trim();

    if (!query) {
      this.filteredSymptoms = this.showAll
        ? this.allSymptoms.filter(s => !this.symptoms.find(sym => sym.name === s))
        : [];
      return;
    }

    this.filteredSymptoms = this.allSymptoms.filter(symptom =>
      symptom.toLowerCase().includes(query) &&
      !this.symptoms.find(s => s.name === symptom)
    );
  }

  toggleShowAll() {
    this.showAll = !this.showAll;

    this.filteredSymptoms = this.showAll
      ? this.allSymptoms.filter(s => !this.symptoms.find(sym => sym.name === s))
      : [];
  }

  // ====================== Mesaj YES/NO ======================

  private normalizeSymptom(name: string): string {
    return name.trim().toLowerCase();
  }

  acceptFollowup(symptom: string) {
    const normalized = this.normalizeSymptom(symptom);

    const exists = this.symptoms.some(
      s => this.normalizeSymptom(s.name) === normalized
    );

    if (!exists) {
      this.symptoms.push({ name: normalized, severity: 1 });
    }
  }

  maybeTriggerFollowUp(predictions: any[]) {
    if (!predictions?.length) return;

    // alegem doar uneori (ex: 30% șansă)
    // const shouldAsk = Math.random() < 0.3;
    const shouldAsk = true;
    if (!shouldAsk) return;

    const top = predictions[0];
    if (!top?.symptoms?.length) return;

    const existingSymptoms = this.symptoms.map(s =>
      this.normalizeSymptom(s.name)
    );

    const availableSymptoms = top.symptoms.filter((symptom: string) =>
      !existingSymptoms.includes(
        this.normalizeSymptom(symptom)
      )
    );

    if (!availableSymptoms.length) return;

    const randomSymptom =
      availableSymptoms[
        Math.floor(Math.random() * availableSymptoms.length)
      ];

    const delayMs = 2000 + Math.random() * 3000;

    timer(delayMs).subscribe(() => {

      this.messages.push({
        type: 'bot-followup',
        symptom: this.normalizeSymptom(randomSymptom)
      });

    });
  }

  declineFollowup(symptom: string) {
    this.messages = this.messages.filter(
      m => !(m.type === 'bot-followup' && m.symptom === symptom)
    );
  }


}