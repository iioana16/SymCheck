export interface DiseaseSymptom {
  disease: string;
  symptoms: string[];
}

export interface DiseaseInfo {
  disease: string;
  description: string;
  precautions: string[];
}

export interface DiseaseDetails {
  disease: string;
  description: string;
  symptoms: string[];
  precautions: string[];
}

// predict

export interface SymptomInput {
  name: string;
  severity: number;
}

export interface ExplanationDTO {
  matchedSymptoms: string[];
  missingSymptoms: string[];
}

export interface DiseasePredictionDTO {
  disease: string;
  confidence: number;
  explanation: ExplanationDTO;

  description?: string | null;
  precautions?: string[] | null;
}

export interface UrgencyDTO {
  level: string;
  message: string;
}

export interface FollowUpQuestionDTO {
  symptom: string;
  weight: number;
}

export interface PredictionResponseDTO {
  predictions: DiseasePredictionDTO[];
  urgency: UrgencyDTO;
  followUpQuestions: FollowUpQuestionDTO[];
  message?: string | null;
}




