export enum MomentType {
  ScoringRun = 0,
  CloseGameFinalMinutes = 1,
  BuzzerBeater = 2
}

export interface Moment {
  gameId: number;
  description: string;
  timestamp: string; 
  momentType: MomentType;
}