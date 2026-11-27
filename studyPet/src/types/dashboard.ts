export interface UserQuestDto {
    id: number;
    name: string;
    description: string;
    iconUrl: string;
    progress: number;
    targetValue: number;
    coinsGranted: number; 
    completedAt: string | null;
    claimedAt: string | null;
}