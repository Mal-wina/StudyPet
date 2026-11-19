import type { AchievementType } from "./achievementTypes";

export interface AchievementDto {
    id: number;
    name: string;
    description: string;
    achievementType: AchievementType;
    targetValue: number;
    imgUrl: string;
    isUnlocked: boolean;
}