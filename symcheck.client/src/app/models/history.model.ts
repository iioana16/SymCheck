import { DiseasePredictionDTO } from "./disease.model";

export interface HistoryEntry {
  symptoms: string[];
  predictions: DiseasePredictionDTO[];
  timestamp?: Date;
}