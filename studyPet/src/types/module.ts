import type { DifficultyLevel } from "./difficultyLevel";

export interface ModuleDto{

        id: number;
        name: string;
        description: string | null;
        
}

export interface CreateModuleDto{

        name: string;
        description: string | null;
        
}

export interface ModuleDetailDto{

        id: number;
        name: string;
        description: string | null;
        allTasks: ModuleTaskDto[];
        
}

export interface ModuleTaskDto{
    id: number;
    difficulty: DifficultyLevel;
    question: string;
    sortOrder: number;
    explanation: string | null;
    options: TaskOptionDto[];
}

export interface TaskOptionDto{
    id: number;
    text: string;
}