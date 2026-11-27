import type { DifficultyLevel } from "./difficultyLevel";
import type { taskOptionDto } from "./taskOption"

export interface moduleTaskDto{
    id: number;
    question: string;
    sortOrder: number;
    options: taskOptionDto[];
}

export interface submitAnswersDto {
  moduleId: number;
  answers: answerDto[];
}

export interface answerDto {
  taskId: number;
  optionId: number;
}

export interface answerResultDto {
  taskId: number;
  isCorrect: boolean;
  coinsEarned: number;
  alreadySolved: boolean;
}

export interface submitResultDto {
  moduleCompleted: boolean;
  totalCoinsEarned: number;
  wallet: number;
  results: answerResultDto[];
}

export interface difficultyDto{
    id: number;
    difficultyLevel: DifficultyLevel;
    coinsGranted: number;
}

export interface moduleTaskAdminDto {
  id: number;
  moduleId: number;
  difficultyId: number;
  question: string;
  sortOrder: number;
  explanation: string | null;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctOption: 'A' | 'B' | 'C' | 'D';
}